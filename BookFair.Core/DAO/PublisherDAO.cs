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

        public PublisherDAO(AuthorDAO authorDAO /*BookDAO bookDAO*/)
        {
            _authorDAO = authorDAO;
            //_bookDAO = bookDAO;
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

            /* Povezivanje Id-eva autora sa njihovim objektima
            foreach (Publisher publisher in _publishers)
            {
                BindData(publisher);
            }*/
        

        private void BindData(Publisher publisher)
        {
            publisher.HeadOfPublisher = _authorDAO.GetAllAuthors().Find(a => a.Id == publisher.AuthorId);

            if (_bookDAO != null)
            {
                // 1. Resetujemo i punimo listu knjiga koje pripadaju ovom izdavaču
                publisher.Books.Clear();
                var publisherBooks = _bookDAO.GetAllBooks().Where(b => b.PublisherId == publisher.Id).ToList();
                foreach (var book in publisherBooks)
                {
                    publisher.Books.Add(book);
                }

                // 2. Resetujemo i punimo listu autora koji rade za ovog izdavača (skupljamo ih iz knjiga)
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

            // Logika za "čišćenje" knjiga: Ako se izdavač obriše, knjige ostaju bez izdavača
            if (_bookDAO != null)
            {
                foreach (var book in _bookDAO.GetAllBooks())
                {
                    if (book.PublisherId == id)
                    {
                        book.PublisherId = -1; // -1 označava da knjiga nema izdavača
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
            /* Logika za proveru iskustva šefa izdavača
            if (hop != null && hop.YearsOfExperience >= 5)
            {
                existing.HeadOfPublisher = hop;
            }
            else
            {
                existing.HeadOfPublisher = null;
            }*/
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

    }
}
