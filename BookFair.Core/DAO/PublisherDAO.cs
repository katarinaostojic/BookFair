using BookFair.Core.Models;
using BookFair.Core.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Core.DAO
{
    internal class PublisherDAO
    {
        private readonly List<Publisher> _publishers;
        private readonly Storage<Publisher> _storage;

        public PublisherDAO()
        {
            _storage = new Storage<Publisher>("publishers.csv");
            _publishers = _storage.Load();
        }
        private int GenerateId()
        {
            if (_publishers.Count == 0) return 1; // Kreću id-evi od jedan
            return _publishers[^1].Id + 1;
        }
        public Publisher AddPublisher(Publisher publisher)
        {
            publisher.Id = GenerateId();
            _publishers.Add(publisher);
            _storage.Save(_publishers);
            return publisher;
        }
        public Publisher? DeletePublisher(int id)
        {
            Publisher? publisher = GetPublisherId(id);
            if (publisher == null) return null;

            _publishers.Remove(publisher);
            _storage.Save(_publishers);
            return publisher;
        }
        public Publisher? GetPublisherId(int id)
        {
            return _publishers.Find(p => p.Id == id);
        }
        public Publisher? EditPublisher(int id, string name, Author hop, int authorId)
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
            existing.AuthorId = hop.Id;
            _storage.Save(_publishers);
            return existing;
        }
        public Publisher? EditPublisher(Publisher p)
        {
            Publisher? existing = GetPublisherId(p.Id);
            if (existing == null) return null;

            existing.PublisherName = p.PublisherName;
            existing.HeadOfPublisher = p.HeadOfPublisher;
            existing.AuthorId = p.AuthorId;

            _storage.Save(_publishers);
            return existing;
        }
        public List<Publisher> GetAllPublishers()
        {
            return _publishers;
        }

    }
}
