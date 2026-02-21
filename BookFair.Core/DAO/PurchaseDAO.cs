using BookFair.Core.Models;
using BookFair.Core.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BookFair.Core.DAO
{
    public class PurchaseDAO
    {
        private readonly List<Purchase> _purchases;
        private readonly Storage<Purchase> _storage;
        private readonly VisitorDAO _visitorDAO;
        private readonly BookDAO _bookDAO;

        public PurchaseDAO(VisitorDAO visitorDAO, BookDAO bookDAO)
        {
            _visitorDAO = visitorDAO;
            _bookDAO = bookDAO;
            _storage = new Storage<Purchase>("purchases.csv");
            _purchases = _storage.Load();

            foreach (Purchase purchase in _purchases)
            {
                purchase.Buyer = _visitorDAO.getVisitorId(purchase.VisitorId);
            }

            foreach (Purchase purchase in _purchases)
            {
                purchase.PurchasedBook = _bookDAO.GetBookId(purchase.BookId);
            }
        }

        private int GenerateId()
        {
            if (_purchases.Count == 0) return 1;
            return _purchases[^1].Id + 1;
        }

        public Purchase AddPurchase(Purchase purchase)
        {
            purchase.Id = GenerateId();
            _purchases.Add(purchase);
            _storage.Save(_purchases);
            purchase.Buyer = _visitorDAO.getVisitorId(purchase.VisitorId);
            purchase.PurchasedBook = _bookDAO.GetBookId(purchase.BookId);


            if (purchase.Buyer != null && purchase.PurchasedBook != null)
            {
                purchase.Buyer.ListOfPurchasedBooks.Add(purchase.PurchasedBook);
            }

            // Da bi nam osvezilo ocenu odmah nakon kupovine
            _visitorDAO.UpdateSingleVisitorScore(purchase.VisitorId, _purchases);

            return purchase;
        }

        public Purchase? DeletePurchase(int id)
        {
            Purchase? purchase = getPurchaseId(id);
            if (purchase == null) return null;

            _purchases.Remove(purchase);
            _storage.Save(_purchases);
            return purchase;
        }

        public Purchase? getPurchaseId(int id)
        {
            return _purchases.Find(p => p.Id == id);
        }

        public Purchase? EditPurchase(int id, int visitorId, int bookId, DateOnly purchaseDate, int rating, string comment)
        {
            Purchase? existing = getPurchaseId(id);
            if (existing == null) return null;

            existing.VisitorId = visitorId;
            existing.Buyer = _visitorDAO.getVisitorId(visitorId);
            existing.BookId = bookId;
            existing.PurchasedBook = _bookDAO.GetBookId(bookId);
            existing.PurchaseDate = purchaseDate;
            existing.Rating = rating;
            existing.Comment = comment;

            _storage.Save(_purchases);
            return existing;
        }

        public Purchase? EditPurchase(Purchase p)
        {
            Purchase? existing = getPurchaseId(p.Id);
            if (existing == null) return null;

            existing.VisitorId = p.VisitorId;
            existing.BookId = p.BookId;
            existing.Buyer = _visitorDAO.getVisitorId(p.VisitorId);
            existing.PurchasedBook = _bookDAO.GetBookId(p.BookId);
            existing.PurchaseDate = p.PurchaseDate;
            existing.Rating = p.Rating;
            existing.Comment = p.Comment;

            _storage.Save(_purchases);
            return existing;
        }

        public List<Purchase> getAllPurchases()
        {
            return _purchases;
        }

        public bool ExistsByBookId(int bookId)
        {
            return _purchases.Any(p => p.BookId == bookId);
        }

        public void DeleteByVisitorId(int visitorId)
        {
            _purchases.RemoveAll(p => p.VisitorId == visitorId);
            _storage.Save(_purchases);
        }
    }
}
