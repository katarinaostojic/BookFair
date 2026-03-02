using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookFair.Core.Controllers
{
    public class AuthorController
    {
        private readonly AuthorDAO _authorDAO;
        private readonly AddressDAO _addressDAO;
        private readonly AuthorBookDAO _authorBookDAO;
        private readonly PublisherDAO _publisherDAO;
        private readonly BookDAO _bookDAO;

        public AuthorController(AuthorDAO authorDAO, AddressDAO addressDAO, AuthorBookDAO authorBookDAO, PublisherDAO publisherDAO, BookDAO bookDAO)
        {
            _authorDAO = authorDAO;
            _addressDAO = addressDAO;
            _authorBookDAO = authorBookDAO;
            _publisherDAO = publisherDAO;
            _bookDAO = bookDAO;
        }

        public void Subscribe(IObserver observer) => _authorDAO.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _authorDAO.Unsubscribe(observer);

        public List<Author> GetAllAuthors()
        {
            var authors = _authorDAO.GetAllAuthors();
            var allBooks = _bookDAO.GetAllBooks();
            var relations = _authorBookDAO.GetAll();

            foreach (var author in authors)
            {
                // Nađi ID-eve knjiga za ovog autora
                var bookIds = relations
                    .Where(ab => ab.AuthorId == author.Id)
                    .Select(ab => ab.BookId)
                    .ToList();

                // Ubaci prave objekte knjiga u listu autora
                author.Books = allBooks.Where(b => bookIds.Contains(b.Id)).ToList();
            }
            return authors;
        }

        public void AddAuthor(Author author, Address address)
        {
            EnsureUniqueIdCard(author);

            var savedAddress = _addressDAO.AddAddress(address);
            author.AddressId = savedAddress.Id;
            _authorDAO.AddAuthor(author);

            // izdavaci autor
            var affectedBookIds = new HashSet<int>();

            _authorBookDAO.RemoveByAuthorId(author.Id);

            if (author.Books != null)
            {
                foreach (var book in author.Books)
                {
                    _authorBookDAO.Add(new AuthorBook
                    {
                        AuthorId = author.Id,
                        BookId = book.Id
                    });

                    affectedBookIds.Add(book.Id); // izdavaci autor
                }
            }

            // izdavaci autor
            foreach (var b in _bookDAO.GetAllBooks().Where(b => affectedBookIds.Contains(b.Id)))
                _bookDAO.SyncAuthors(b);

            // izdavaci autor
            _bookDAO.NotifyObservers();
        }

        public void UpdateAuthor(Author author, Address address)
        {
            EnsureUniqueIdCard(author);

            // address.Id i author.AddressId moraju vec biti postavljeni
            _addressDAO.UpdateAddress(address);
            _authorDAO.UpdateAuthor(author);

            // zapamti koje su knjige bile vezane PRE brisanja da bi znala sta sve treba osveziti za izdavaci_autor
            var affectedBookIds = _authorBookDAO.GetAll()
                .Where(ab => ab.AuthorId == author.Id)
                .Select(ab => ab.BookId)
                .ToHashSet();

            _authorBookDAO.RemoveByAuthorId(author.Id);

            if (author.Books != null)
            {
                foreach (var book in author.Books)
                {
                    _authorBookDAO.Add(new AuthorBook
                    {
                        AuthorId = author.Id,
                        BookId = book.Id
                    });

                    affectedBookIds.Add(book.Id); //izdavaci autor
                }
            }

            //izdavaci autor
            foreach (var b in _bookDAO.GetAllBooks().Where(b => affectedBookIds.Contains(b.Id)))
                _bookDAO.SyncAuthors(b);

            _bookDAO.NotifyObservers();
        }

        public void DeleteAuthor(int authorId)
        {
            // Nađi sve knjige ovog autora
            var authorBookIds = _authorBookDAO.GetAll()
                .Where(ab => ab.AuthorId == authorId)
                .Select(ab => ab.BookId)
                .ToList();

            // Za svaku knjigu proveri koliko autora ima
            foreach (var bookId in authorBookIds)
            {
                var authorCount = _authorBookDAO.GetAll()
                    .Count(ab => ab.BookId == bookId);

                if (authorCount == 1)
                    throw new InvalidOperationException("Err_DeleteAuthor_IsOnlyAuthor");
            }

            bool isHead = _publisherDAO.GetAllPublishers().Any(p => p.AuthorId == authorId);
            if (isHead)
                throw new InvalidOperationException("Err_DeleteAuthor_IsHead");

            _authorBookDAO.RemoveByAuthorId(authorId);
            _authorDAO.RemoveAuthor(authorId);
        }

        public Author GetAuthorById(int id)
        {
            return GetAllAuthors().FirstOrDefault(a => a.Id == id);
        }

        private void EnsureUniqueIdCard(Author author)
        {
            string lk = (author.IdCardNumber ?? "").Trim();
            if (string.IsNullOrWhiteSpace(lk)) return;

            bool exists = _authorDAO.GetAllAuthors().Any(a =>
                a.Id != author.Id &&
                string.Equals((a.IdCardNumber ?? "").Trim(), lk, StringComparison.OrdinalIgnoreCase));

            if (exists)
                throw new InvalidOperationException("Err_Unique_IdCard");
        }
    }
}