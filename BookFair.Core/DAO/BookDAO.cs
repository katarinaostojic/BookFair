using BookFair.Core.Models;
using BookFair.Core.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Core.DAO;
public class BookDAO
{
    private readonly List<Book> _books;
    private readonly Storage<Book> _storage;
    private readonly AuthorDAO _authorDAO;

    public BookDAO(AuthorDAO authorDAO)
    {
        _authorDAO = authorDAO;
        _storage = new Storage<Book>("books.csv");
        _books = _storage.Load();

        // Povezivanje Id-eva autora sa njihovim objektima
        foreach (Book book in _books)
        {
            BindAuthors(book);
        }
    }

    private void BindAuthors(Book book)
    {
        //mora biti prvo prazna lista
        book.Authors.Clear();
        foreach (int id in book.AuthorIds)
        {
            Author? author = _authorDAO.GetAllAuthors().Find(a => a.Id == id);
            if (author != null)
            {
                book.Authors.Add(author);
            }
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
        _storage.Save(_books);
        BindAuthors(book);
        return book;
    }

    public Book? RemoveBook(int id)
    {
        Book? book = GetBookId(id);
        if (book == null) return null;

        _books.Remove(book);
        _storage.Save(_books);
        return book;
    }
    public Book? GetBookId(int id)
    {
        return _books.Find(b => b.Id == id);
    }
    public Book? UpdateBook(int id, string isbn, string title, string genre, int releaseYear, double price, int pageCount, List<int> authorIds, int publisherId)
    {
        Book? oldBook = GetBookId(id);
        if (oldBook == null) return null;

        oldBook.ISBN = isbn;
        oldBook.Title = title;
        oldBook.Genre = genre;
        oldBook.ReleaseYear = releaseYear;
        oldBook.Price = price;
        oldBook.PageCount = pageCount;
        oldBook.AuthorIds = authorIds;
        oldBook.PublisherId = publisherId;

        //ako su se id-evi autora promenili
        BindAuthors(oldBook); 
        _storage.Save(_books);
        return oldBook;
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
        oldBook.AuthorIds = b.AuthorIds;
        oldBook.PublisherId = b.PublisherId;

        BindAuthors(oldBook);
        _storage.Save(_books);
        return oldBook;
    }

    public List<Book> GetAllBooks()
    {
        return _books;
    }

}
