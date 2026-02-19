using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookFair.Core.Controllers
{
    public class BookController
    {
        private readonly BookDAO _bookDAO;
        private readonly AuthorDAO _authorDAO;
        private readonly PublisherDAO _publisherDAO;
        private readonly AuthorBookDAO _authorBookDAO;

        public BookController(BookDAO bookDAO, AuthorDAO authorDAO, PublisherDAO publisherDAO, AuthorBookDAO authorBookDAO)
        {
            _bookDAO = bookDAO;
            _authorDAO = authorDAO;
            _publisherDAO = publisherDAO;
            _authorBookDAO = authorBookDAO;
        }

        public void Subscribe(IObserver observer) => _bookDAO.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _bookDAO.Unsubscribe(observer);

        public List<Book> GetAllBooks() => _bookDAO.GetAllBooks();
        public List<Author> GetAllAuthors() => _authorDAO.GetAllAuthors();
        public List<Publisher> GetAllPublishers() => _publisherDAO.GetAllPublishers();

        public Book AddBookWithAuthors(Book book, List<int> authorIds)
        {
            if (authorIds == null || authorIds.Count == 0)
                throw new InvalidOperationException("Morate izabrati bar jednog autora.");

            var saved = _bookDAO.AddBook(book);

            foreach (var authorId in authorIds)
                _authorBookDAO.Add(new AuthorBook(authorId, saved.Id));

            _bookDAO.UpdateBook(saved);

            return saved;
        }


        public void UpdateBookWithAuthors(Book book, List<int> authorIds)
        {
            if (authorIds == null || authorIds.Count == 0)
                throw new InvalidOperationException("Morate izabrati bar jednog autora.");

            _authorBookDAO.RemoveByBookId(book.Id);
            foreach (var authorId in authorIds)
                _authorBookDAO.Add(new AuthorBook(authorId, book.Id));

            var updated = _bookDAO.UpdateBook(book);
            if (updated == null)
                throw new InvalidOperationException("Knjiga nije pronađena.");
        }


        public void DeleteBook(int bookId)
        {
            _authorBookDAO.RemoveByBookId(bookId);

            _bookDAO.RemoveBook(bookId);
        }

    }
}
