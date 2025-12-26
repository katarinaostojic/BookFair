using BookFair.Core.Models;
using BookFair.Core.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Core.DAO
{
    public class PublisherDAO
    {
        private readonly List<Publisher> _publishers;
        private readonly Storage<Publisher> _storage;
        private readonly AuthorDAO _authorDAO;
        private readonly BookDAO _bookDAO;

        public PublisherDAO(AuthorDAO authorDAO, BookDAO bookDAO)
        {
            _authorDAO = authorDAO;
            _bookDAO = bookDAO;
            _storage = new Storage<Publisher>("publishers.csv");
            _publishers = _storage.Load();

            // Povezivanje Id-eva autora sa njihovim objektima
            foreach (Publisher publisher in _publishers)
            {
                BindData(publisher);
            }
        }

        private void BindData(Publisher publisher)
        {
            publisher.HeadOfPublisher = _authorDAO.GetAllAuthors().Find(a => a.Id == publisher.AuthorId);

            publisher.Books.Clear();
            var allBooks = _bookDAO.GetAllBooks();
            foreach (var book in allBooks)
            {
                if (book.PublisherId == publisher.Id)
                {
                    publisher.Books.Add(book);
                }
            }

            publisher.Authors.Clear();
            foreach (var book in publisher.Books)
            {
                foreach (var author in book.Authors)
                {
                    // Dodajemo autora samo ako već nije u listi (da izbegnemo duplikate)
                    if (!publisher.Authors.Any(a => a.Id == author.Id))
                    {
                        publisher.Authors.Add(author);
                    }
                }
            }
        }

        private int GenerateId()
        {
            if (_publishers.Count == 0) return 1; 
            return _publishers[^1].Id + 1;
        }
        public Publisher AddPublisher(Publisher publisher)
        {
            publisher.Id = GenerateId();
            _publishers.Add(publisher);
            _storage.Save(_publishers);
            BindData(publisher);
            return publisher;
        }
        public Publisher? DeletePublisher(int id)
        {
            Publisher? publisher = GetPublisherId(id);
            if (publisher == null) return null;

            foreach (var book in _bookDAO.GetAllBooks())
            {
                if (book.PublisherId == id)
                {
                    book.PublisherId = -1;
                }
            }

            _publishers.Remove(publisher);
            _storage.Save(_publishers);
            return publisher;
        }
        public Publisher? GetPublisherId(int id)
        {
            return _publishers.Find(p => p.Id == id);
        }
        public Publisher? EditPublisher(int id, string name, Author hop)
        {
            Publisher? existing = GetPublisherId(id);
            if (existing == null) return null;

            existing.PublisherName = name;
            // Logika za proveru iskustva šefa izdavača
            if (hop != null && hop.YearsOfExperience >= 5)
            {
                existing.HeadOfPublisher = hop;
            }
            else
            {
                existing.HeadOfPublisher = null;
            }
            BindData(existing);
            _storage.Save(_publishers);
            return existing;
        }
        public Publisher? EditPublisher(Publisher p)
        {
            Publisher? existing = GetPublisherId(p.Id);
            if (existing == null) return null;

            existing.PublisherName = p.PublisherName;
            existing.HeadOfPublisher = p.HeadOfPublisher;
            BindData(existing);
            _storage.Save(_publishers);
            return existing;
        }
        public List<Publisher> GetAllPublishers()
        {
            return _publishers;
        }

    }
}
