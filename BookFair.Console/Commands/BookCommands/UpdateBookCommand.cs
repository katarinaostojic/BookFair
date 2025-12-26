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
    private readonly AuthorBookDAO _authorBookDao;
    private readonly PublisherDAO _publisherDao;

    public UpdateBookCommand(BookDAO bookDao, AuthorDAO authorDao, AuthorBookDAO authorBookDao, PublisherDAO publisherDao)
    {
        _bookDao = bookDao;
        _authorDao = authorDao;
        _authorBookDao = authorBookDao;
        _publisherDao = publisherDao;
    }

    public void Execute()
    {
        System.Console.Write("\nEnter Book ID to update: ");
        if (!int.TryParse(System.Console.ReadLine(), out int id)) return;

        Book? oldBook = _bookDao.GetAllBooks().Find(b => b.Id == id);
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

        System.Console.WriteLine("\nAvailable Publishers:");
        var publishers = _publisherDao.GetAllPublishers();
        publishers.ForEach(p => System.Console.WriteLine($"{p.Id}: {p.PublisherName}"));

        System.Console.Write($"New Publisher ID [{oldBook.PublisherId}]: ");
        string pubIn = System.Console.ReadLine() ?? "";
        int pubId = oldBook.PublisherId;
        if (!string.IsNullOrEmpty(pubIn) && int.TryParse(pubIn, out int newPubId))
        {
            if (publishers.Any(p => p.Id == newPubId)) pubId = newPubId;
            else System.Console.WriteLine("Invalid Publisher ID, keeping old one.");
        }

        System.Console.Write("Do you want to update authors? (y/n): ");
        if (System.Console.ReadLine()?.ToLower() == "y")
        {
            _authorBookDao.RemoveByBookId(id);
            _authorDao.GetAllAuthors().ForEach(a => System.Console.WriteLine($"{a.Id}: {a.FirstName} {a.LastName}"));

            while (true)
            {
                System.Console.Write("Enter Author ID to add (or '0' to finish): ");
                if (int.TryParse(System.Console.ReadLine(), out int authorId))
                {
                    if (authorId == 0) break;
                    if (_authorDao.GetAllAuthors().Any(a => a.Id == authorId))
                    {
                        _authorBookDao.Add(new AuthorBook(authorId, id));
                        System.Console.WriteLine("Author added.");
                    }
                    else System.Console.WriteLine("Author not found.");
                }
            }
        }

        oldBook.ISBN = isbn;
        oldBook.Title = title;
        oldBook.Genre = genre;
        oldBook.ReleaseYear = year;
        oldBook.Price = price;
        oldBook.PageCount = pages;
        oldBook.PublisherId = pubId;

        _bookDao.UpdateBook(oldBook);
        _bookDao.SyncAuthors(oldBook);
        _bookDao.SyncPublisher(oldBook);

        System.Console.WriteLine("Book updated successfully!");
    }
}