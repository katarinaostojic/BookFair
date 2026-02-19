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

        public AuthorController(AuthorDAO authorDAO, AddressDAO addressDAO, AuthorBookDAO authorBookDAO, PublisherDAO publisherDAO)
        {
            _authorDAO = authorDAO;
            _addressDAO = addressDAO;
            _authorBookDAO = authorBookDAO;
            _publisherDAO = publisherDAO;
        }

        public void Subscribe(IObserver observer) => _authorDAO.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _authorDAO.Unsubscribe(observer);

        public List<Author> GetAllAuthors() => _authorDAO.GetAllAuthors();

        public void AddAuthor(Author author, Address address)
        {
            var savedAddress = _addressDAO.AddAddress(address);
            author.AddressId = savedAddress.Id;
            _authorDAO.AddAuthor(author);
        }

        public void UpdateAuthor(Author author, Address address)
        {
            // address.Id i author.AddressId moraju vec biti postavljeni
            _addressDAO.UpdateAddress(address);
            _authorDAO.UpdateAuthor(author);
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
