using BookFair.Core.Models;
using BookFair.Core.Storage;
using System.Net;
using System.Numerics;

namespace BookFair.Core.DAO;

public class VisitorDAO
{
    private readonly List<Visitor> _visitors;
    private readonly Storage<Visitor> _storage;
    private readonly AddressDAO _addressDAO;

    public VisitorDAO(AddressDAO addressDAO)
    {
        _addressDAO = addressDAO;
        _storage = new Storage<Visitor>("visitors.csv");
        _visitors = _storage.Load();

        foreach (Visitor visitor in _visitors)
        {
            visitor.Address = _addressDAO.getAddressId(visitor.AddressId);
        }
    }

    private int GenerateId()
    {
        if (_visitors.Count == 0) return 1; 
        return _visitors[^1].Id + 1;
    }

    public Visitor AddVisitor(Visitor visitor)
    {
        visitor.Id = GenerateId();
        _visitors.Add(visitor);
        _storage.Save(_visitors);
        visitor.Address = _addressDAO.getAddressId(visitor.AddressId);
        return visitor;
    }

        
        
    public Visitor? DeleteVisitor(int id)
    {
        Visitor? visitor = getVisitorId(id);
        if (visitor == null) return null;

        _visitors.Remove(visitor);
        _storage.Save(_visitors);
        return visitor;
    }

        
        
    public Visitor? getVisitorId(int id)
    {
        return _visitors.Find(v => v.Id == id);
    }


        
    public Visitor? EditVisitor(int id, string firstName, string lastName, DateOnly dob, int addressId, string phone, string email,
                    string mnc, int cyom, MembershipStatus ms, double ars)
    {
        Visitor? existing = getVisitorId(id);
        if (existing == null) return null;

        existing.FirstName = firstName;
        existing.LastName = lastName;
        existing.DateOfBirth = dob;
        existing.Address = _addressDAO.getAddressId(addressId);
        existing.AddressId = addressId;
        existing.PhoneNumber = phone;
        existing.Email = email;
        existing.MembershipNumberCard = mnc;
        existing.CurrentYearOfMembership = cyom;
        existing.VisitorStatus = ms;
        existing.AverageReviewScore = ars;

        _storage.Save(_visitors);
        return existing;
    }

    public Visitor? EditVisitor(Visitor v)
    {
        Visitor? existing = getVisitorId(v.Id);
        if (existing == null) return null;

        existing.FirstName = v.FirstName;
        existing.LastName = v.LastName;
        existing.DateOfBirth = v.DateOfBirth;
        existing.Address = _addressDAO.getAddressId(v.AddressId);
        existing.AddressId = v.AddressId;
        existing.PhoneNumber = v.PhoneNumber;
        existing.Email = v.Email;
        existing.MembershipNumberCard = v.MembershipNumberCard;
        existing.CurrentYearOfMembership = v.CurrentYearOfMembership;
        existing.VisitorStatus = v.VisitorStatus;
        existing.AverageReviewScore = v.AverageReviewScore;

        _storage.Save(_visitors);
        return existing;
    }

    public List<Visitor> getAllVisitors()
    {
        return _visitors;
    }

    public void BindPurchasesAndCalculateScores(List<Purchase> allPurchases)
    {
        foreach (var visitor in _visitors)
        {
            // 1. Filtriramo kupovine samo za ovog posetioca
            var visitorPurchases = allPurchases.Where(p => p.VisitorId == visitor.Id).ToList();

            if (visitorPurchases.Count > 0)
            {
                // 2. Računamo prosek ocena
                // .Average je LINQ metoda koja sabira sve i deli sa brojem elemenata
                visitor.AverageReviewScore = visitorPurchases.Average(p => p.Rating);
            }
            else
            {
                // Ako nema kupovina, prosek je 0
                visitor.AverageReviewScore = 0;
            }
        }

        // 3. SNIMANJE: Ovo je ključno da bi prosek ostao zapamćen u fajlu
        _storage.Save(_visitors);
    }
}

