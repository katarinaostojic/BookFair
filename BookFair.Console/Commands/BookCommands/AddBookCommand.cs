using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Linq;

namespace BookFair.Console.Commands.BookCommands;

public class AddBookCommand
{
    private readonly BookDAO _bookDao;
    private readonly AuthorDAO _authorDao;
    private readonly AuthorBookDAO _authorBookDao;
    private readonly PublisherDAO _publisherDao;

    public AddBookCommand(BookDAO bookDao, AuthorDAO authorDao, AuthorBookDAO authorBookDao, PublisherDAO publisherDao)
    {
        _bookDao = bookDao;
        _authorDao = authorDao;
        _authorBookDao = authorBookDao;
        _publisherDao = publisherDao;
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
        int.TryParse(System.Console.ReadLine(), out int releaseYear);

        System.Console.Write("Price: ");
        double.TryParse(System.Console.ReadLine(), out double price);

        System.Console.Write("Page Count: ");
        int.TryParse(System.Console.ReadLine(), out int pageCount);

        System.Console.WriteLine("\nAvailable Publishers:");
        var publishers = _publisherDao.GetAllPublishers();
        publishers.ForEach(p => System.Console.WriteLine($"{p.Id}: {p.PublisherName}"));

        int publisherId;
        while (true)
        {
            System.Console.Write("Enter Publisher ID: ");
            if (int.TryParse(System.Console.ReadLine(), out publisherId) && publishers.Any(p => p.Id == publisherId)) break;
            System.Console.WriteLine("Invalid Publisher ID. Please choose from the list.");
        }

        Book newBook = new Book(0, isbn, title, genre, releaseYear, price, pageCount, publisherId);
        _bookDao.AddBook(newBook);

        System.Console.WriteLine("\nAvailable Authors:");
        _authorDao.GetAllAuthors().ForEach(a => System.Console.WriteLine($"{a.Id}: {a.FirstName} {a.LastName}"));

        while (true)
        {
            System.Console.Write("Enter Author ID to add (or '0' to finish): ");
            if (int.TryParse(System.Console.ReadLine(), out int authorId))
            {
                if (authorId == 0) break;
                if (_authorDao.GetAllAuthors().Any(a => a.Id == authorId))
                {
                    _authorBookDao.Add(new AuthorBook(authorId, newBook.Id));
                    System.Console.WriteLine("Author added.");
                }
                else System.Console.WriteLine("Author not found.");
            }
        }

        _bookDao.SyncPublisher(newBook);
        _bookDao.SyncAuthors(newBook);
        System.Console.WriteLine("Book successfully added!");
    }
}