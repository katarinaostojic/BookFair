using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookFair.Console.Commands.BookCommands;

public class UpdateBookCommand
{
    private readonly BookDAO _bookDao;
    private readonly AuthorDAO _authorDao;

    public UpdateBookCommand(BookDAO bookDao, AuthorDAO authorDao)
    {
        _bookDao = bookDao;
        _authorDao = authorDao;
    }

    public void Execute()
    {
        System.Console.Write("Enter Book ID to update: ");
        if (!int.TryParse(System.Console.ReadLine(), out int id)) return;

        Book? oldBook = _bookDao.GetBookId(id);
        if (oldBook == null) { System.Console.WriteLine("Book not found."); return; }

        System.Console.WriteLine("Press Enter to keep old value.");

        System.Console.Write($"New ISBN [{oldBook.ISBN}]: ");
        string isbn = System.Console.ReadLine() ?? "";
        if (string.IsNullOrEmpty(isbn)) isbn = oldBook.ISBN;

        System.Console.Write($"New Title [{oldBook.Title}]: ");
        string title = System.Console.ReadLine() ?? "";
        if (string.IsNullOrEmpty(title)) title = oldBook.Title;

        System.Console.Write($"New Genre [{oldBook.Genre}]: ");
        string genre = System.Console.ReadLine() ?? "";
        if (string.IsNullOrEmpty(genre)) genre = oldBook.Genre;

        System.Console.Write($"New Release Year [{oldBook.ReleaseYear}]: ");
        string yearIn = System.Console.ReadLine() ?? "";
        int year = string.IsNullOrEmpty(yearIn) ? oldBook.ReleaseYear : int.Parse(yearIn);

        System.Console.Write($"New Price [{oldBook.Price}]: ");
        string priceIn = System.Console.ReadLine() ?? "";
        double price = string.IsNullOrEmpty(priceIn) ? oldBook.Price : double.Parse(priceIn);

        System.Console.Write($"New Page Count [{oldBook.PageCount}]: ");
        string pagesIn = System.Console.ReadLine() ?? "";
        int pages = string.IsNullOrEmpty(pagesIn) ? oldBook.PageCount : int.Parse(pagesIn);

        System.Console.Write($"New Publisher ID [{oldBook.PublisherId}]: ");
        string pubIn = System.Console.ReadLine() ?? "";
        int pubId = string.IsNullOrEmpty(pubIn) ? oldBook.PublisherId : int.Parse(pubIn);

        System.Console.Write($"New Author IDs [{string.Join(";", oldBook.AuthorIds)}]: ");
        string authIn = System.Console.ReadLine() ?? "";
        List<int> authorIds = string.IsNullOrEmpty(authIn) ? oldBook.AuthorIds :
                             authIn.Split(';').Select(int.Parse).ToList();

        _bookDao.UpdateBook(id, isbn, title, genre, year, price, pages, authorIds, pubId);
        System.Console.WriteLine("Book updated!");
    }
}