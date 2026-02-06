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
public class AuthorDAO : Subject
{
    private readonly List<Author> _authors;
    private readonly Storage<Author> _storage;
    private readonly AddressDAO _addressDAO;

    public AuthorDAO(AddressDAO addressDAO)
    {
        _addressDAO = addressDAO;
        _storage = new Storage<Author>("authors.csv");
        _authors = _storage.Load();

        foreach (Author author in _authors)
        {
            author.Address = _addressDAO.getAddressId(author.AddressId);
        }

    }

    private int GenerateId()
    {
        if (_authors.Count == 0) return 1;
        return _authors[^1].Id + 1;
    }

    public Author AddAuthor(Author author)
    {
        author.Id = GenerateId();
        _authors.Add(author);
        _storage.Save(_authors);
        author.Address = _addressDAO.getAddressId(author.AddressId);

        NotifyObservers();
        return author;
    }

    public Author? RemoveAuthor(int id)
    {
        Author? author = getAuthorId(id);
        if (author == null) return null;

        _authors.Remove(author);
        _storage.Save(_authors);

        NotifyObservers();
        return author;

    }
    public Author? getAuthorId(int id)
    {
        return _authors.Find(a => a.Id == id);
    }

    public Author? UpdateAuthor(int id, string firstName, string lastName, DateOnly dob, string email, string phone, string idCard, int xp, int addressId)
    {
        Author? oldAuthor = getAuthorId(id);
        if (oldAuthor == null) return null;

        oldAuthor.Id = id;
        oldAuthor.FirstName = firstName;
        oldAuthor.LastName = lastName;
        oldAuthor.DateOfBirth = dob;
        oldAuthor.AddressId = addressId;
        oldAuthor.Address = _addressDAO.getAddressId(addressId);
        oldAuthor.Email = email;
        oldAuthor.PhoneNumber = phone;
        oldAuthor.IdCardNumber = idCard;
        oldAuthor.YearsOfExperience = xp;

        _storage.Save(_authors);

        NotifyObservers();
        return oldAuthor;
    }
    public Author? UpdateAuthor(Author a)
    {
        Author? oldAuthor = getAuthorId(a.Id);
        if (oldAuthor == null) return null;

        oldAuthor.Id = a.Id;
        oldAuthor.FirstName = a.FirstName;
        oldAuthor.LastName = a.LastName;
        oldAuthor.DateOfBirth = a.DateOfBirth;
        oldAuthor.AddressId = a.AddressId;
        oldAuthor.Address = _addressDAO.getAddressId(a.AddressId);
        oldAuthor.Email = a.Email;
        oldAuthor.PhoneNumber = a.PhoneNumber;
        oldAuthor.IdCardNumber = a.IdCardNumber;
        oldAuthor.YearsOfExperience = a.YearsOfExperience;

        _storage.Save(_authors);

        NotifyObservers();
        return oldAuthor;
    }
    public List<Author> GetAllAuthors()
    {
        return new List<Author>(_authors);
    }

}
