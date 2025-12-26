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
    private readonly AuthorBookDAO _authorBookDao;

    public AddBookCommand(BookDAO bookDao, AuthorDAO authorDao, AuthorBookDAO authorBookDao)
    {
        _bookDao = bookDao;
        _authorDao = authorDao;
        _authorBookDao = authorBookDao;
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

        int releaseYear;
        while (true)
        {
            System.Console.Write("Release Year: ");
            if (int.TryParse(System.Console.ReadLine(), out releaseYear) && releaseYear > 0 && releaseYear <= DateTime.Now.Year)
            {
                break;
            }
            System.Console.WriteLine($"Error! Please enter a valid year between 1 and {DateTime.Now.Year}.");
        }

        double price;
        while (true)
        {
            System.Console.Write("Price: ");
            if (double.TryParse(System.Console.ReadLine(), out price) && price > 0)
            {
                break;
            }
            System.Console.WriteLine("Error! Price must be a number greater than 0.");
        }

        int pageCount;
        while (true)
        {
            System.Console.Write("Page Count: ");
            if (int.TryParse(System.Console.ReadLine(), out pageCount) && pageCount > 0)
            {
                break;
            }
            System.Console.WriteLine("Error! Page count must be greater than 0.");
        }

        System.Console.Write("Publisher ID: ");
        int publisherId = int.Parse(System.Console.ReadLine() ?? "-1");

        Book newBook = new Book(isbn, title, genre, releaseYear, price, pageCount, publisherId);
        _bookDao.AddBook(newBook);

        System.Console.WriteLine("\nAvailable Authors:");
        _authorDao.GetAllAuthors().ForEach(a => System.Console.WriteLine($"{a.Id}: {a.FirstName} {a.LastName}"));

        while (true)
        {
            System.Console.Write("Enter Author ID (or '0' to finish): ");
            if (int.TryParse(System.Console.ReadLine(), out int authorId))
            {
                if (authorId == 0) break;

                if (_authorDao.getAuthorId(authorId) != null)
                {
                    _authorBookDao.Add(new AuthorBook(authorId, newBook.Id));
                    System.Console.WriteLine($"Author {authorId} added to this book.");
                }
                else
                {
                    System.Console.WriteLine("Author not found. Try again.");
                }
            }
        }

        _bookDao.SyncAuthors(newBook);
        System.Console.WriteLine("Book and author relations successfully added!");
    }
}