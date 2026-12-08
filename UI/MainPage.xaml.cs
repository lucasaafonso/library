using System;
using BookLibrary.Model;
using Library.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Library;

public partial class MainPage : ContentPage
{
    private readonly BookService _bookService;
    private readonly IServiceProvider _services;

    public MainPage(BookService bookService, IServiceProvider services)
    {
        InitializeComponent();
        _bookService = bookService;
        _services = services;
        booksList.ItemsSource = _bookService.Books;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        booksList.ItemsSource = null;
        booksList.ItemsSource = _bookService.Books;
        var count = _bookService.Books.Count;
        bookCountLabel.Text = count == 1 ? "1 livro na biblioteca" : $"{count} livros na biblioteca";
    }

    private async void OnAddBookClicked(object? sender, EventArgs e)
    {
        var page = _services.GetRequiredService<BookFormPage>();
        page.PrepareForCreate();
        await Shell.Current.Navigation.PushModalAsync(new NavigationPage(page));
    }

    private async void OnEditBookClicked(object? sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is not Book book)
            return;

        var page = _services.GetRequiredService<BookFormPage>();
        page.PrepareForEdit(book);
        await Shell.Current.Navigation.PushModalAsync(new NavigationPage(page));
    }

    private async void OnDetailsClicked(object? sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is not Book book)
            return;

        await Shell.Current.GoToAsync($"{nameof(BookDetailsPage)}?bookId={book.Id}");
    }
}
