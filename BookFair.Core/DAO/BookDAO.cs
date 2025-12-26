using BookFair.Core.Models;
using BookFair.Core.Storage;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookFair.Core.DAO;

public class BookDAO
{
    private readonly List<Book> _books;
    private readonly Storage<Book> _storage;
    private readonly AuthorDAO _authorDAO;
    private readonly AuthorBookDAO _authorBookDAO;
    // Sklonjen 'readonly' jer se dodeljuje naknadno kroz SetPublisherDAO
    private PublisherDAO _publisherDAO;

    public BookDAO(AuthorDAO authorDAO, AuthorBookDAO authorBookDAO)
    {
        _authorDAO = authorDAO;
        _authorBookDAO = authorBookDAO;
        _storage = new Storage<Book>("books.csv");
        _books = _storage.Load();

        foreach (Book book in _books)
        {
            BindAuthors(book);
            // BindPublisher ne zovemo ovde jer _publisherDAO još uvek nije postavljen u Program.cs
        }
    }

    // Metoda koja rešava kružnu zavisnost (Circular Dependency)
    public void SetPublisherDAO(PublisherDAO publisherDAO)
    {
        _publisherDAO = publisherDAO;
        foreach (Book book in _books)
        {
            BindPublisher(book);
        }
    }

    private void BindAuthors(Book book)
    {
        book.Authors.Clear();
        List<int> authorIds = _authorBookDAO.GetAuthorIdsByBookId(book.Id);

        foreach (int id in authorIds)
        {
            Author? author = _authorDAO.GetAllAuthors().Find(a => a.Id == id);
            if (author != null)
            {
                book.Authors.Add(author);
            }
        }
    }

    private void BindPublisher(Book book)
    {
        // Provera da li je DAO postavljen da ne bi pukao program
        if (_publisherDAO != null)
        {
            book.Publisher = _publisherDAO.GetAllPublishers().Find(p => p.Id == book.PublisherId);
        }
    }

    private int GenerateId()
    {
        if (_books.Count == 0) return 1;
        return _books[^1].Id + 1;
    }

    public Book AddBook(Book book)
    {
        book.Id = GenerateId();
        _books.Add(book);
        BindAuthors(book);
        BindPublisher(book);
        _storage.Save(_books);
        return book;
    }

    public Book? RemoveBook(int id)
    {
        Book? book = GetBookId(id);
        if (book == null) return null;

        _books.Remove(book);
        _storage.Save(_books);
        _authorBookDAO.RemoveByBookId(id);

        return book;
    }

    public Book? GetBookId(int id)
    {
        return _books.Find(b => b.Id == id);
    }

    public Book? UpdateBook(int id, string isbn, string title, string genre, int releaseYear, double price, int pageCount, int publisherId)
    {
        Book? oldBook = GetBookId(id);
        if (oldBook == null) return null;

        oldBook.ISBN = isbn;
        oldBook.Title = title;
        oldBook.Genre = genre;
        oldBook.ReleaseYear = releaseYear;
        oldBook.Price = price;
        oldBook.PageCount = pageCount;
        oldBook.PublisherId = publisherId;

        BindAuthors(oldBook);
        BindPublisher(oldBook);
        _storage.Save(_books);
        return oldBook;
    }

    public void SyncAuthors(Book book)
    {
        BindAuthors(book);
    }

    public Book? UpdateBook(Book b)
    {
        Book? oldBook = GetBookId(b.Id);
        if (oldBook == null) return null;

        oldBook.ISBN = b.ISBN;
        oldBook.Title = b.Title;
        oldBook.Genre = b.Genre;
        oldBook.ReleaseYear = b.ReleaseYear;
        oldBook.Price = b.Price;
        oldBook.PageCount = b.PageCount;
        oldBook.PublisherId = b.PublisherId;

        BindAuthors(oldBook);
        BindPublisher(oldBook);
        _storage.Save(_books);
        return oldBook;
    }

    public List<Book> GetAllBooks()
    {
        return _books;
    }
}