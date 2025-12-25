using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookFair.Console.Commands.BookCommands;

public class AddBookCommand
{
    private readonly BookDAO _bookDao;
    private readonly AuthorDAO _authorDao;

    public AddBookCommand(BookDAO bookDao, AuthorDAO authorDao)
    {
        _bookDao = bookDao;
        _authorDao = authorDao;
    }

    public void Execute()
    {
        System.Console.WriteLine("\n--- ADD NEW BOOK ---");

        System.Console.Write("ISBN: ");
        string isbn = System.Console.ReadLine() ?? "";

        System.Console.Write("Title: ");
        string title = System.Console.ReadLine() ?? "";

        System.Console.Write("Genre: ");
        string genre = System.Console.ReadLine() ?? "";

        System.Console.Write("Release Year: ");
        int releaseYear = int.Parse(System.Console.ReadLine() ?? "0");

        System.Console.Write("Price: ");
        double price = double.Parse(System.Console.ReadLine() ?? "0");

        System.Console.Write("Page Count: ");
        int pageCount = int.Parse(System.Console.ReadLine() ?? "0");

        System.Console.Write("Publisher ID: ");
        int publisherId = int.Parse(System.Console.ReadLine() ?? "-1");

        // Unos više autora
        System.Console.WriteLine("\nAvailable Authors:");
        foreach (var author in _authorDao.GetAllAuthors())
        {
            System.Console.WriteLine($"{author.Id}: {author.FirstName} {author.LastName}");
        }
        System.Console.Write("Enter Author IDs (separated by ';' e.g. 1;2): ");
        string authInput = System.Console.ReadLine() ?? "";
        List<int> authorIds = authInput.Split(';')
                                      .Where(s => !string.IsNullOrWhiteSpace(s))
                                      .Select(int.Parse)
                                      .ToList();

        Book newBook = new Book(isbn, title, genre, releaseYear, price, pageCount, authorIds, publisherId);
        _bookDao.AddBook(newBook);
        System.Console.WriteLine("Book successfully added!");
    }
}