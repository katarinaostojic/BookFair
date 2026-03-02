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
        private readonly PurchaseDAO _purchaseDAO;
        private readonly VisitorBookDAO _visitorBookDAO;

        public BookController(BookDAO bookDAO, AuthorDAO authorDAO, PublisherDAO publisherDAO, AuthorBookDAO authorBookDAO,
                              VisitorBookDAO visitorBookDAO, PurchaseDAO purchaseDAO)
        {
            _bookDAO = bookDAO;
            _authorDAO = authorDAO;
            _publisherDAO = publisherDAO;
            _authorBookDAO = authorBookDAO;
            _visitorBookDAO = visitorBookDAO;
            _purchaseDAO = purchaseDAO;
        }

        public void Subscribe(IObserver observer) => _bookDAO.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _bookDAO.Unsubscribe(observer);

        public List<Book> GetAllBooks() => _bookDAO.GetAllBooks();
        public List<Author> GetAllAuthors() => _authorDAO.GetAllAuthors();
        public List<Publisher> GetAllPublishers() => _publisherDAO.GetAllPublishers();

        // izdavac_knjige - knjige izdavaca
        public List<Book> GetBooksByPublisher(int publisherId)
        {
            return _bookDAO.GetAllBooks()
                .Where(b => b.PublisherId == publisherId)
                .ToList();
        }

        // izdavac_autori - svi autori čije knjige su izdate kod izabranog izdavača
        public List<Author> GetAuthorsByPublisher(int publisherId)
        {
            var books = GetBooksByPublisher(publisherId);

            return books
                .SelectMany(b => b.Authors ?? new List<Author>())
                .GroupBy(a => a.Id)
                .Select(g => g.First())
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName)
                .ToList();
        }

        public Book AddBookWithAuthors(Book book, List<int> authorIds)
        {
            EnsureUniqueISBN(book);

            if (authorIds == null || authorIds.Count == 0)
                throw new InvalidOperationException("Err_Book_MustHaveAuthor");

            var saved = _bookDAO.AddBook(book);

            foreach (var authorId in authorIds)
                _authorBookDAO.Add(new AuthorBook(authorId, saved.Id));

            _bookDAO.UpdateBook(saved);

            return saved;
        }

        public void UpdateBookWithAuthors(Book book, List<int> authorIds)
        {
            EnsureUniqueISBN(book);

            if (authorIds == null || authorIds.Count == 0)
                throw new InvalidOperationException("Err_Book_MustHaveAuthor");

            _authorBookDAO.RemoveByBookId(book.Id);
            foreach (var authorId in authorIds)
                _authorBookDAO.Add(new AuthorBook(authorId, book.Id));

            var updated = _bookDAO.UpdateBook(book);
            if (updated == null)
                throw new InvalidOperationException("Err_Book_NotFound");
        }

        public void UpdatePublisher(Publisher publisher)
        {
            var updated = _publisherDAO.EditPublisher(publisher);

            if (updated == null)
                throw new InvalidOperationException("Err_Publisher_NotFound");
        }

        public void SyncAuthors(Book book)
        {
            _bookDAO.SyncAuthors(book);
        }

        public void RefreshAllAuthors()
        {
            _bookDAO.RefreshAllAuthors();
        }

        public void Notify()
        {
            _bookDAO.NotifyObservers();
        }

        public void DeleteBook(int bookId)
        {
            // 1) Kupovine = istorija -> NE sme da se briše knjiga
            if (_purchaseDAO.ExistsByBookId(bookId))
                throw new InvalidOperationException("Err_DeleteBook_HasPurchases");

            // 2) Wishlist veza može kaskadno da se očisti (nije istorija)
            if (_visitorBookDAO.ExistsByBookId(bookId))
            {
                _visitorBookDAO.RemoveByBookId(bookId);
            }

            // 3) Autor–knjiga relacija: kaskadno brisanje veze
            _authorBookDAO.RemoveByBookId(bookId);

            // brisanje
            _bookDAO.RemoveBook(bookId);
        }

        public Book GetBookById(int id)
        {
            return GetAllBooks().FirstOrDefault(b => b.Id == id);
        }

        private void EnsureUniqueISBN(Book book)
        {
            string isbn = (book.ISBN ?? "").Trim();
            if (string.IsNullOrWhiteSpace(isbn)) return;

            bool exists = _bookDAO.GetAllBooks().Any(b =>
                b.Id != book.Id &&
                string.Equals((b.ISBN ?? "").Trim(), isbn, StringComparison.OrdinalIgnoreCase));

            if (exists)
                throw new InvalidOperationException("Err_Unique_ISBN");
        }
    }
}