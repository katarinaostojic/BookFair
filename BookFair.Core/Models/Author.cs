using BookFair.Core.Serialization;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BookFair.Core.Models;
public class Author : ISerializable
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public DateOnly DateOfBirth { get; set; }

    //Povezivanje
    //ceo objekat adresa
    public Address Address { get; set; }
    //samo id adrese
    public int AddressId { get; set; }

    public string PhoneNumber { get; set; }

    public string Email { get; set; }

    //string jer moze imati nule na pocetku
    public string IdCardNumber { get; set; }

    public int YearsOfExperience { get; set; }

    public List<Book> Books { get; set; }

    public Author() 
    {
        Id = -1;
        FirstName = string.Empty;
        LastName = string.Empty;
        DateOfBirth = DateOnly.MinValue;
        Address = new Address();
        PhoneNumber = string.Empty;
        Email = string.Empty;
        IdCardNumber = string.Empty;
        YearsOfExperience = -1;
        Books = new List<Book>();
 
    }

    public Author(int id, string firstName, string lastName, DateOnly dob, string email, string phone, string idCard, int xp, int addressId)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dob;
        AddressId = addressId;
        Address = new Address();
        Email = email;
        PhoneNumber = phone;
        IdCardNumber = idCard;
        YearsOfExperience = xp;
        Books = new List<Book>();

    }

    public Author(string firstName, string lastName, DateOnly dob, string email, string phone, string idCard, int xp, int addressId)
    {
        Id = -1;
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dob;
        AddressId = addressId;
        Address = new Address();
        Email = email;
        PhoneNumber = phone;
        IdCardNumber = idCard;
        YearsOfExperience = xp;
        Books = new List<Book>();

    }

    public Author(string firstName, string lastName, DateOnly dob, string email, string phone, string idCard, int xp, Address address)
    {
        Id = -1;
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dob;
        Email = email;
        PhoneNumber = phone;
        IdCardNumber = idCard;
        YearsOfExperience = xp;
        Address = address;
        AddressId = address.Id;
        Books = new List<Book>();
    }

    public string[] ToCSV()
    {
        string[] csvValues = {Id.ToString(),
                              FirstName,
                              LastName,
                              DateOfBirth.ToString("o"),
                              AddressId.ToString(),
                              Email,
                              PhoneNumber,
                              IdCardNumber,
                              YearsOfExperience.ToString()};
        return csvValues;
    }

    public void FromCSV(string[] values)
    { 
        Id = int.Parse(values[0]);
        FirstName = values[1];  
        LastName = values[2];
        DateOfBirth = DateOnly.Parse(values[3]);
        AddressId = int.Parse(values[4]);
        Email = values[5];
        PhoneNumber = values[6];
        IdCardNumber  = values[7];
        YearsOfExperience = int.Parse(values[8]);
        
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append($"Id: {Id} \n");
        sb.Append($"First Name: {FirstName} \n");
        sb.Append($"Last Name: {LastName} \n");
        sb.Append($"Date of Birth: {DateOfBirth.ToShortDateString()} \n");
        if (Address != null)
        {
            sb.Append($"Adresa: {Address.Street} {Address.Number}, {Address.City}, {Address.Country} \n");
        }
        else
        {
            sb.Append($"Adresa: [ID: {AddressId}] (Nisu učitani detalji adrese) \n");
        }
        sb.Append($"Email: {Email} \n");
        sb.Append($"Phone number: {PhoneNumber} \n");
        sb.Append($"Id-Card number: {IdCardNumber} \n");
        sb.Append($"Years of experience: {YearsOfExperience} \n");
        sb.Append("List of books: ");

        if (Books != null && Books.Count > 0)
        {
             sb.Append(string.Join(", ", Books.Select(b => b.Title)));
        }
        else
        {
             sb.Append("This author has written no books!");
        }
        

        return sb.ToString();
    }
}
