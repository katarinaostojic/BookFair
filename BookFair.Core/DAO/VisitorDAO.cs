using BookFair.Core.Models;
using BookFair.Core.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using BookFair.Core.Observer;

namespace BookFair.Core.DAO;

public class VisitorDAO : Subject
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

        NotifyObservers();
        return visitor;
    }

        
        
    public Visitor? DeleteVisitor(int id)
    {
        Visitor? visitor = getVisitorId(id);
        if (visitor == null) return null;

        _visitors.Remove(visitor);
        _storage.Save(_visitors);

        NotifyObservers();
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

        NotifyObservers();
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

        NotifyObservers();
        return existing;
    }

    public List<Visitor> getAllVisitors()
    {
        return new List<Visitor>(_visitors);
    }

    public void BindPurchasesAndCalculateScores(List<Purchase> allPurchases)
    {
        foreach (var visitor in _visitors)
        {
            //Filtriramo kupovine samo za ovog posetioca
            var visitorPurchases = allPurchases.Where(p => p.VisitorId == visitor.Id).ToList();

            if (visitorPurchases.Count > 0)
            {
                visitor.AverageReviewScore = visitorPurchases.Average(p => p.Rating);
            }
            else
            {
                visitor.AverageReviewScore = 0;
            }
        }
        _storage.Save(_visitors);
    }


    public void UpdateSingleVisitorScore(int visitorId, List<Purchase> allPurchases)
    {
        Visitor? visitor = getVisitorId(visitorId);
        if (visitor == null) return;

        var scores = allPurchases
            .Where(p => p.VisitorId == visitorId)
            .Select(p => p.Rating)
            .ToList();

        visitor.AverageReviewScore = scores.Count > 0 ? scores.Average() : 0;

        _storage.Save(_visitors);
    }


    public void BindBooksToVisitors(List<Purchase> allPurchases)
    {
        foreach (var visitor in _visitors)
        {
            visitor.ListOfPurchasedBooks.Clear();

            // Pronalazimo sve knjige koje je ovaj posetilac kupio
            var visitorBooks = allPurchases
                .Where(p => p.VisitorId == visitor.Id && p.PurchasedBook != null)
                .Select(p => p.PurchasedBook)
                .ToList();

            visitor.ListOfPurchasedBooks.AddRange(visitorBooks);
        }
    }




}

