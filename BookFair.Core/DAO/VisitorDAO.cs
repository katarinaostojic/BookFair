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


        
    public Visitor? EditVisitor(int id, string firstName, string lastName, DateTime dob, Address a, string phone, string email,
                    string mnc, int cyom, MembershipStatus ms, int ars)
    {
        Visitor? existing = getVisitorId(id);
        if (existing == null) return null;

        existing.FirstName = firstName;
        existing.LastName = lastName;
        existing.DateOfBirth = dob;
        existing.AddressId = a.Id;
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
}

