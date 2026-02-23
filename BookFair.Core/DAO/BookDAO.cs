using BookFair.Core.Models;
using BookFair.Core.Storage;
using BookFair.Core.Observer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookFair.Core.DAO;

public class BookDAO : Subject
{
    private readonly List<Book> _books;
    private readonly Storage<Book> _storage;
    private readonly AuthorDAO _authorDAO;
    private readonly AuthorBookDAO _authorBookDAO;
    private readonly PublisherDAO _publisherDAO;

    public BookDAO(AuthorDAO authorDAO, AuthorBookDAO authorBookDAO, PublisherDAO publisherDAO)
    {
        _authorDAO = authorDAO;
        _authorBookDAO = authorBookDAO;
        _publisherDAO = publisherDAO;
        _storage = new Storage<Book>("books.csv");
        _books = _storage.Load();

        foreach (Book book in _books)
        {
            BindAuthors(book);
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
        book.Publisher = _publisherDAO.GetAllPublishers().Find(p => p.Id == book.PublisherId);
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
        _storage.Save(_books);

        NotifyObservers();
        return book;
    }

    public Book? RemoveBook(int id)
    {
        Book? book = GetBookId(id);
        if (book == null) return null;

        _books.Remove(book);
        _storage.Save(_books);
        _authorBookDAO.RemoveByBookId(id);

        NotifyObservers();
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

        NotifyObservers();
        return oldBook;
    }

    public void SyncAuthors(Book book)
    {
        BindAuthors(book);
        //izdavac knjige i autor
        _publisherDAO.BindBooksAndAuthors(_books);
    }

    public void RefreshAllAuthors()
    {
        foreach (var book in _books)
        {
            BindAuthors(book);
        }
        _publisherDAO.BindBooksAndAuthors(_books);
    }

    public void SyncPublisher(Book book)
    {
        if (_publisherDAO != null)
        {
            book.Publisher = _publisherDAO.GetAllPublishers().Find(p => p.Id == book.PublisherId);
        }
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
        _publisherDAO.BindBooksAndAuthors(_books);
        _storage.Save(_books);

        NotifyObservers();
        return oldBook;
    }

    public List<Book> GetAllBooks()
    {
        return _books;
    }
}