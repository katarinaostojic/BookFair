using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookFair.Core.Controllers
{
    public class VisitorController
    {
        private readonly VisitorDAO _visitorDAO;
        private readonly AddressDAO _addressDAO;
        private readonly VisitorBookDAO _visitorBookDAO;
        private readonly PurchaseDAO _purchaseDAO;
        private readonly BookDAO _bookDAO;


        public VisitorController(VisitorDAO visitorDAO, AddressDAO addressDAO, VisitorBookDAO visitorBookDAO,
                                 PurchaseDAO purchaseDAO, BookDAO bookDAO)
        {
            _visitorDAO = visitorDAO;
            _addressDAO = addressDAO;
            _visitorBookDAO = visitorBookDAO;
            _purchaseDAO = purchaseDAO;
            _bookDAO = bookDAO;
        }

        public void Subscribe(IObserver observer) => _visitorDAO.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _visitorDAO.Unsubscribe(observer);

        public List<Visitor> GetAllVisitors() => _visitorDAO.getAllVisitors();

        public void AddVisitor(Visitor visitor, Address address)
        {
            var savedAddress = _addressDAO.AddAddress(address);
            visitor.AddressId = savedAddress.Id;
            _visitorDAO.AddVisitor(visitor);
        }

        public void UpdateVisitor(Visitor visitor, Address address)
        {
            _addressDAO.UpdateAddress(address);
            _visitorDAO.EditVisitor(visitor);
        }

        public void DeleteVisitor(int visitorId)
        {
            _visitorDAO.DeleteVisitor(visitorId);
            _purchaseDAO.DeleteByVisitorId(visitorId);
            _visitorDAO.DeleteVisitor(visitorId);
        }

        //prikaz liste želja
        public List<Book> GetWishlistBooks(int visitorId)
        {
            var bookIds = _visitorBookDAO.GetBookIdsByVisitorId(visitorId);
            return bookIds
                .Select(id => _bookDAO.GetBookId(id))
                .Where(b => b != null)
                .Select(b => b!)
                .ToList();
        }

        //uklanjanje knjige sa liste želja
        public void RemoveBookFromWishlist(int visitorId, int bookId)
        {
            _visitorBookDAO.RemoveWishlist(visitorId, bookId);
        }

        //lista kupovina posetioca
        public List<Purchase> GetPurchasesForVisitor(int visitorId)
        {
            return _purchaseDAO.getAllPurchases()
                .Where(p => p.VisitorId == visitorId)
                .ToList();
        }

        //upis kupovine (ukloni iz želja i upiši u kupovine)
        public Purchase AddPurchaseFromWishlist(int visitorId, int bookId, DateOnly purchaseDate, int rating)
        {
            if (rating < 1 || rating > 5)
                throw new ArgumentOutOfRangeException(nameof(rating), "Ocena mora biti u opsegu 1-5.");

            // ukloni iz liste želja
            _visitorBookDAO.RemoveWishlist(visitorId, bookId);

            // upiši kupovinu
            var purchase = new Purchase(visitorId, bookId, purchaseDate, rating, string.Empty);
            return _purchaseDAO.AddPurchase(purchase);
        }
        public void AddBookToWishlist(int visitorId, int bookId)
        {
            if (!_visitorBookDAO.ExistsWishlist(visitorId, bookId))
            {
                var visitorBook = new VisitorBook(visitorId, bookId);
                _visitorBookDAO.Add(visitorBook); // Koristimo Add jer se tako zove u tvom DAO
            }
        }

        public void DeletePurchase(int purchaseId)
        {
            // 1. Prvo nađemo kupovinu da bismo znali čija je (zbog ID-a posetioca)
            var purchase = _purchaseDAO.getPurchaseId(purchaseId);
            if (purchase == null) return;

            int visitorId = purchase.VisitorId;

            // 2. Brišemo je iz baze
            _purchaseDAO.DeletePurchase(purchaseId);

            // 3. OBAVEZNO: Pozivamo ažuriranje ocene posetioca (kao što imaš u AddPurchase)
            // Bez ovoga, prosečna ocena u glavnoj tabeli se ne bi promenila nakon poništavanja
            _visitorDAO.UpdateSingleVisitorScore(visitorId, _purchaseDAO.getAllPurchases());
        }

        // posetilac autori
        public List<Author> GetWishlistAuthors(int visitorId)
        {
            var wishlistBooks = GetWishlistBooks(visitorId);

            // jedinstveni autori (isti autor može imati više knjiga u listi želja)
            return wishlistBooks
                .SelectMany(b => b.Authors ?? new List<Author>())
                .GroupBy(a => a.Id)
                .Select(g => g.First())
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName)
                .ToList();
        }
    }
}

