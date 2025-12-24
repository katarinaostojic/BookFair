using BookFair.Core.Models;
using BookFair.Core.Storage;

namespace BookFair.Core.DAO
{
    internal class VisitorDAO
    {
        private readonly List<Visitor> _visitors;
        private readonly Storage<Visitor> _storage;

        public VisitorDAO()
        {
            _storage = new Storage<Visitor>("visitors.csv");
            _visitors = _storage.Load();
        }

        
        // 8.1 ADD VISITOR
        public Visitor AddVisitor(Visitor visitor)
        {
            _visitors.Add(visitor);
            _storage.Save(_visitors);
            return visitor;
        }

        
        // 8.3 DELETE VISITOR
        public Visitor? DeleteVisitor(string membershipNumber)
        {
            Visitor? visitor = GetVisitorByMembershipNumber(membershipNumber);
            if (visitor == null) return null;

            _visitors.Remove(visitor);
            _storage.Save(_visitors);
            return visitor;
        }

        
        // HELPER – GET BY MEMBERSHIP NUMBER
        public Visitor? GetVisitorByMembershipNumber(string membershipNumber)
        {
            return _visitors.Find(v => v.MembershipNumberCard == membershipNumber);
        }


        // 8.2 EDIT VISITOR
        public Visitor? EditVisitor(Visitor updated)
        {
            Visitor? existing = GetVisitorByMembershipNumber(updated.MembershipNumberCard);
            if (existing == null) return null;

            existing.FirstName = updated.FirstName;
            existing.LastName = updated.LastName;
            existing.DateOfBirth = updated.DateOfBirth;
            //existing.Address = updated.Address;
            existing.PhoneNumber = updated.PhoneNumber;
            existing.Email = updated.Email;
            existing.CurrentYearOfMembership = updated.CurrentYearOfMembership;
            existing.VisitorStatus = updated.VisitorStatus;
            existing.AverageReviewScore = updated.AverageReviewScore;
            existing.ListOfPurchasedBooks = updated.ListOfPurchasedBooks;
            existing.WishList = updated.WishList;

            _storage.Save(_visitors);
            return existing;
        }


        // 8.4 GET ALL VISITORS
        public List<Visitor> GetAllVisitors()
        {
            return _visitors;
        }
    }
}
