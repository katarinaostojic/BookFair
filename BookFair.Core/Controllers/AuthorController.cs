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
            var savedAddress = _addressDAO.AddAddress(address);
            author.AddressId = savedAddress.Id;
            _authorDAO.AddAuthor(author);

            _authorBookDAO.RemoveByAuthorId(author.Id);

            // Zatim dodajemo nove veze za svaku knjigu iz liste
            if (author.Books != null)
            {
                foreach (var book in author.Books)
                {
                    // Kreiramo novi model veze (pretpostavljam da se zove AuthorBook)
                    var relation = new AuthorBook
                    {
                        AuthorId = author.Id,
                        BookId = book.Id
                    };
                    _authorBookDAO.Add(relation);
                }
            }
        }

        public void UpdateAuthor(Author author, Address address)
        {
            // address.Id i author.AddressId moraju vec biti postavljeni
            _addressDAO.UpdateAddress(address);
            _authorDAO.UpdateAuthor(author);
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
                }
            }
            _bookDAO.RefreshAllAuthors();
            _authorDAO.NotifyObservers();
            _bookDAO.NotifyObservers();
        }

        public void DeleteAuthor(int authorId)
        {
            bool hasBooks = _authorBookDAO.GetAll().Any(ab => ab.AuthorId == authorId);
            if (hasBooks)
                throw new InvalidOperationException("Autor ne može biti obrisan jer je povezan sa knjigama.");

            bool isHead = _publisherDAO.GetAllPublishers().Any(p => p.AuthorId == authorId);
            if (isHead)
                throw new InvalidOperationException("Autor ne može biti obrisan jer je postavljen kao šef izdavača.");

            _authorDAO.RemoveAuthor(authorId);
        }
    }
}
