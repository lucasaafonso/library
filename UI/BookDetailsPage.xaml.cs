using BookLibrary.Model;
using BookcaseLibrary.Model;
using Library.Services;

namespace Library;

public partial class BookDetailsPage : ContentPage, IQueryAttributable
{
    private readonly BookService _bookService;
    private readonly BookcaseService _bookcaseService;
    private readonly ReadingProgressService _progressService;
    private Book? _book;
    private IDispatcherTimer? _displayTimer;

    public BookDetailsPage(BookService bookService, BookcaseService bookcaseService, ReadingProgressService progressService)
    {
        InitializeComponent();
        _bookService = bookService;
        _bookcaseService = bookcaseService;
        _progressService = progressService;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("bookId", out var value) && int.TryParse(value?.ToString(), out var bookId))
        {
            _book = _bookService.GetBookById(bookId);
            RefreshDetails();
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshDetails();
        if (_book is not null && _progressService.GetForBook(_book).IsReading)
            StartDisplayTimer();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _displayTimer?.Stop();
    }

    private void RefreshDetails()
    {
        if (_book is null)
        {
            titleLabel.Text = "Livro não encontrado";
            return;
        }

        var progress = _progressService.GetForBook(_book);
        titleLabel.Text = _book.Title;
        authorLabel.Text = $"Autor: {_book.Author.Name}";
        metadataLabel.Text = $"Gênero: {_book.Genre.Name} · Editora: {_book.Publisher.Name} · Ano: {(_book.YearPublished == 0 ? "Não informado" : _book.YearPublished)} · {_book.Pages} páginas";
        var bookcases = _bookcaseService.GetBookcasesForBook(_book);
        bookcaseLabel.Text = bookcases.Count == 0
            ? "Sem estante"
            : $"Estantes: {string.Join(", ", bookcases.Select(bookcase => bookcase.Name))}";
        pagesReadEntry.Text = progress.PagesRead.ToString();
        progressBar.Progress = progress.GetProgressPercentage() / 100;
        progressLabel.Text = $"{progress.PagesRead} de {_book.Pages} páginas · {progress.GetProgressPercentage():0.#}%";
        timeLabel.Text = FormatTime(_progressService.GetTimeSpentReading(_book));
        startButton.IsEnabled = !progress.IsReading;
        stopButton.IsEnabled = progress.IsReading;
    }

    private async void OnUpdateProgressClicked(object? sender, EventArgs e)
    {
        if (_book is null)
            return;

        if (!int.TryParse(pagesReadEntry.Text, out var pagesRead) || !_progressService.SetPagesRead(_book, pagesRead))
        {
            await DisplayAlertAsync("Página inválida", $"Informe um valor entre 0 e {_book.Pages}.", "OK");
            return;
        }

        RefreshDetails();
    }

    private void OnStartReadingClicked(object? sender, EventArgs e)
    {
        if (_book is null)
            return;

        _progressService.StartReading(_book);
        RefreshDetails();
        StartDisplayTimer();
    }

    private void OnStopReadingClicked(object? sender, EventArgs e)
    {
        if (_book is null)
            return;

        _progressService.StopReading(_book);
        _displayTimer?.Stop();
        RefreshDetails();
    }

    private void StartDisplayTimer()
    {
        _displayTimer ??= Dispatcher.CreateTimer();
        _displayTimer.Interval = TimeSpan.FromSeconds(1);
        _displayTimer.Tick -= OnDisplayTimerTick;
        _displayTimer.Tick += OnDisplayTimerTick;
        _displayTimer.Start();
    }

    private void OnDisplayTimerTick(object? sender, EventArgs e)
    {
        if (_book is not null)
            timeLabel.Text = FormatTime(_progressService.GetTimeSpentReading(_book));
    }

    private static string FormatTime(TimeSpan time) =>
        $"{(int)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}";
}