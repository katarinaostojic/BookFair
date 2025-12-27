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
        private BookDAO _bookDAO;

        public PublisherDAO(AuthorDAO authorDAO)
        {
            _authorDAO = authorDAO;
            _storage = new Storage<Publisher>("publishers.csv");
            _publishers = _storage.Load();
        }

            public void SetBookDAO(BookDAO bookDAO)
            {
                _bookDAO = bookDAO;
                foreach (var publisher in _publishers)
                {
                    BindData(publisher);
                }
            }
        

        private void BindData(Publisher publisher)
        {
            publisher.HeadOfPublisher = _authorDAO.GetAllAuthors().Find(a => a.Id == publisher.AuthorId);

            if (_bookDAO != null)
            {
                // Resetujemo i punimo listu knjiga koje pripadaju ovom izdavaču
                publisher.Books.Clear();
                var publisherBooks = _bookDAO.GetAllBooks().Where(b => b.PublisherId == publisher.Id).ToList();
                foreach (var book in publisherBooks)
                {
                    publisher.Books.Add(book);
                }

                // Resetujemo i punimo listu autora koji rade za ovog izdavača (skupljamo ih iz knjiga)
                publisher.Authors.Clear();
                foreach (var book in publisher.Books)
                {
                    foreach (var author in book.Authors)
                    {
                        if (!publisher.Authors.Any(a => a.Id == author.Id))
                        {
                            publisher.Authors.Add(author);
                        }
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

            if (_bookDAO != null)
            {
                foreach (var book in _bookDAO.GetAllBooks())
                {
                    if (book.PublisherId == id)
                    {
                        book.PublisherId = -1; 
                        book.Publisher = null;
                    }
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
        public Publisher? EditPublisher(int id, string name, int hopId)
        {
            Publisher? existing = GetPublisherId(id);
            if (existing == null) return null;

            existing.PublisherName = name;
            BindData(existing);
            _storage.Save(_publishers);
            return existing;
        }
        public Publisher? EditPublisher(Publisher p)
        {
            Publisher? existing = GetPublisherId(p.Id);
            if (existing == null) return null;

            existing.PublisherName = p.PublisherName;
            existing.AuthorId = p.AuthorId;
            BindData(existing);
            _storage.Save(_publishers);
            return existing;
        }
        public List<Publisher> GetAllPublishers()
        {
            return _publishers;
        }

        public void BindBooksAndAuthors(List<Book> allBooks)
        {
            foreach (var publisher in _publishers)
            {
                // 1. Očisti liste da ne bi duplirao podatke
                publisher.Books.Clear();
                publisher.Authors.Clear();

                // 2. Pronađi sve knjige ovog izdavača
                var publisherBooks = allBooks.Where(b => b.PublisherId == publisher.Id).ToList();
                publisher.Books.AddRange(publisherBooks);

                // 3. Izvuci sve jedinstvene autore iz tih knjiga
                var publisherAuthors = publisherBooks
                    .SelectMany(b => b.Authors)
                    .DistinctBy(a => a.Id) // Potreban using System.Linq
                    .ToList();
                publisher.Authors.AddRange(publisherAuthors);
            }
        }

    }
}
