using BookFair.Core.Models;
using BookFair.Core.Storage;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookFair.Core.DAO;

public class AuthorBookDAO
{
    private readonly List<AuthorBook> _authorBooks;
    private readonly Storage<AuthorBook> _storage;

    public AuthorBookDAO()
    {
        _storage = new Storage<AuthorBook>("authors_books.csv");
        _authorBooks = _storage.Load();
    }

    public void Add(AuthorBook relation)
    {
        _authorBooks.Add(relation);
        _storage.Save(_authorBooks);
    }

    public List<int> GetAuthorIdsByBookId(int bookId)
    {
        List<int> ids = new List<int>();
        foreach (var ab in _authorBooks)
        {
            if (ab.BookId == bookId)
            {
                ids.Add(ab.AuthorId);
            }
        }
        return ids;
    }

    public void RemoveByBookId(int bookId)
    {
        _authorBooks.RemoveAll(ab => ab.BookId == bookId);
        _storage.Save(_authorBooks);
    }
    public void RemoveByAuthorId(int authorId)
    {
        _authorBooks.RemoveAll(ab => ab.AuthorId == authorId);
        _storage.Save(_authorBooks);
    }

    public List<AuthorBook> GetAll()
    {
        return _authorBooks;
    }
}