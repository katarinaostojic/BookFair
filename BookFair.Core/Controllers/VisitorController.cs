using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;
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

        public VisitorController(
            VisitorDAO visitorDAO,
            AddressDAO addressDAO,
            VisitorBookDAO visitorBookDAO,
            PurchaseDAO purchaseDAO,
            BookDAO bookDAO)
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

        private void EnsureUniqueMembershipCard(Visitor visitor)
        {
            string ck = (visitor.MembershipNumberCard ?? "").Trim();
            if (string.IsNullOrWhiteSpace(ck)) return;

            bool exists = _visitorDAO.getAllVisitors().Any(v =>
                v.Id != visitor.Id &&
                string.Equals((v.MembershipNumberCard ?? "").Trim(), ck, StringComparison.OrdinalIgnoreCase));

            if (exists)
                throw new InvalidOperationException("Err_Unique_MembershipCard");
        }

        public void AddVisitor(Visitor visitor, Address address)
        {
            EnsureUniqueMembershipCard(visitor);

            var savedAddress = _addressDAO.AddAddress(address);
            visitor.AddressId = savedAddress.Id;

            _visitorDAO.AddVisitor(visitor);
            _visitorDAO.NotifyObservers();
        }

        public void UpdateVisitor(Visitor visitor, Address address)
        {
            EnsureUniqueMembershipCard(visitor);

            _addressDAO.UpdateAddress(address);
            _visitorDAO.EditVisitor(visitor);

            _visitorDAO.NotifyObservers();
        }

        public void DeleteVisitor(int visitorId)
        {
            // 1) obriši zavisnosti (da ne puknu FK)
            _purchaseDAO.DeleteByVisitorId(visitorId);

            var bookIds = _visitorBookDAO.GetBookIdsByVisitorId(visitorId);
            foreach (var bookId in bookIds)
                _visitorBookDAO.RemoveWishlist(visitorId, bookId);

            // 2) obriši posetioca
            _visitorDAO.DeleteVisitor(visitorId);

            // 3) osveži prikaz
            _visitorDAO.NotifyObservers();
        }

        public List<Book> GetWishlistBooks(int visitorId)
        {
            var bookIds = _visitorBookDAO.GetBookIdsByVisitorId(visitorId);

            return bookIds
                .Select(id => _bookDAO.GetBookId(id))
                .Where(b => b != null)
                .Select(b => b!)
                .ToList();
        }

        public void RemoveBookFromWishlist(int visitorId, int bookId)
        {
            _visitorBookDAO.RemoveWishlist(visitorId, bookId);
            _visitorDAO.NotifyObservers();
        }

        public void AddBookToWishlist(int visitorId, int bookId)
        {
            if (!_visitorBookDAO.ExistsWishlist(visitorId, bookId))
            {
                var visitorBook = new VisitorBook(visitorId, bookId);
                _visitorBookDAO.Add(visitorBook);

                _visitorDAO.NotifyObservers();
            }
        }

        // lista kupovina posetioca
        public List<Purchase> GetPurchasesForVisitor(int visitorId)
        {
            return _purchaseDAO.getAllPurchases()
                .Where(p => p.VisitorId == visitorId)
                .ToList();
        }

        public void BindPurchasesAndCalculateScores(List<Purchase> allPurchases)
        {
            var visitors = _visitorDAO.getAllVisitors();

            foreach (var visitor in visitors)
            {
                var visitorPurchases = allPurchases
                    .Where(p => p.VisitorId == visitor.Id)
                    .ToList();

                visitor.AverageReviewScore =
                    visitorPurchases.Count > 0
                        ? visitorPurchases.Average(p => p.Rating)
                        : 0;
            }
        }

        public void BindBooksToVisitors(List<Purchase> allPurchases)
        {
            var visitors = _visitorDAO.getAllVisitors();

            foreach (var visitor in visitors)
            {
                visitor.ListOfPurchasedBooks.Clear();

                var visitorBooks = allPurchases
                    .Where(p => p.VisitorId == visitor.Id && p.PurchasedBook != null)
                    .Select(p => p.PurchasedBook!)
                    .ToList();

                visitor.ListOfPurchasedBooks.AddRange(visitorBooks);
            }
        }

        public Purchase AddPurchaseFromWishlist(int visitorId, int bookId, DateOnly purchaseDate, int rating)
        {
            if (rating < 1 || rating > 5)
                throw new ArgumentOutOfRangeException(nameof(rating), "Err_Rating_OutOfRange");

            // ukloni iz liste želja
            _visitorBookDAO.RemoveWishlist(visitorId, bookId);

            // upiši kupovinu
            var purchase = new Purchase(visitorId, bookId, purchaseDate, rating, string.Empty);
            var saved = _purchaseDAO.AddPurchase(purchase);

            // ako score zavisi od kupovina, osveži ga
            _visitorDAO.UpdateSingleVisitorScore(visitorId, _purchaseDAO.getAllPurchases());

            _visitorDAO.NotifyObservers();
            return saved;
        }

        public void DeletePurchase(int purchaseId)
        {
            var purchase = _purchaseDAO.getPurchaseId(purchaseId);
            if (purchase == null) return;

            int visitorId = purchase.VisitorId;

            _purchaseDAO.DeletePurchase(purchaseId);

            _visitorDAO.UpdateSingleVisitorScore(visitorId, _purchaseDAO.getAllPurchases());

            _visitorDAO.NotifyObservers();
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

        public List<Visitor> GetVisitorsByAuthorWishlist(int authorId)
        {
            var allVisitors = _visitorDAO.getAllVisitors();

            return allVisitors
                .Where(v =>
                {
                    var wishlistBooks = GetWishlistBooks(v.Id);
                    return wishlistBooks.Any(b =>
                        b.Authors != null && b.Authors.Any(a => a.Id == authorId));
                })
                .GroupBy(v => v.Id)
                .Select(g => g.First())
                .OrderBy(v => v.LastName)
                .ThenBy(v => v.FirstName)
                .ToList();
        }

        public List<Visitor> GetVisitorsWithBothOnWishlist(int bookId1, int bookId2)
        {
            return _visitorDAO.getAllVisitors()
                .Where(v =>
                {
                    var wishlist = GetWishlistBooks(v.Id).Select(b => b.Id).ToList();
                    return wishlist.Contains(bookId1) && wishlist.Contains(bookId2);
                })
                .ToList();
        }

        public List<Visitor> GetVisitorsBoughtFirstNotSecond(int bookId1, int bookId2)
        {
            return _visitorDAO.getAllVisitors()
                .Where(v =>
                {
                    var purchases = GetPurchasesForVisitor(v.Id).Select(p => p.BookId).ToList();
                    return purchases.Contains(bookId1) && !purchases.Contains(bookId2);
                })
                .ToList();
        }
    }
}