using BookFair.Core.Models;
using BookFair.Core.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Core.DAO
{
    public class VisitorBookDAO
    {
        private readonly List<VisitorBook> _visitorBooks;
        private readonly Storage<VisitorBook> _storage;

        public VisitorBookDAO()
        {
            _storage = new Storage<VisitorBook>("visitors_books.csv");
            _visitorBooks = _storage.Load();
        }

        public void Add(VisitorBook relation)
        {
            _visitorBooks.Add(relation);
            _storage.Save(_visitorBooks);
        }

        public List<int> GetBookIdsByVisitorId(int visitorId)
        {
            List<int> ids = new List<int>();
            foreach (var vb in _visitorBooks)
            {
                if (vb.VisitorId == visitorId)
                {
                    ids.Add(vb.BookId);
                }
            }
            return ids;
        }

        public List<int> GetVisitorIdsByBookId(int bookId)
        {
            List<int> ids = new List<int>();
            foreach (var vb in _visitorBooks)
            {
                if (vb.BookId == bookId)
                {
                    ids.Add(vb.VisitorId);
                }
            }
            return ids;
        }

        public void RemoveByVisitorId(int visitorId)
        {
            _visitorBooks.RemoveAll(vb => vb.VisitorId == visitorId);
            _storage.Save(_visitorBooks);
        }

        public void RemoveByBookId(int bookId)
        {
            _visitorBooks.RemoveAll(vb => vb.BookId == bookId);
            _storage.Save(_visitorBooks);
        }

        // Uklanja jednu konkretnu vezu posetilac-knjiga (za brisanje sa liste želja)
        public void RemoveWishlist(int visitorId, int bookId)
        {
            _visitorBooks.RemoveAll(vb => vb.VisitorId == visitorId && vb.BookId == bookId);
            _storage.Save(_visitorBooks);
        }

        public bool ExistsWishlist(int visitorId, int bookId)
        {
            return _visitorBooks.Any(vb => vb.VisitorId == visitorId && vb.BookId == bookId);
        }

        public bool ExistsByBookId(int bookId)
        {
            return _visitorBooks.Any(vb => vb.BookId == bookId);
        }

        public List<VisitorBook> GetAll()
        {
            return _visitorBooks;
        }
    }
}
