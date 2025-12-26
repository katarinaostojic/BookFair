using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;

namespace BookFair.Console.Commands.AuthorCommands;

public class AddAuthorCommand
{
    private readonly AuthorDAO _authorDao;
    private readonly AddressDAO _addressDao;

    public AddAuthorCommand(AuthorDAO authorDao, AddressDAO addressDao)
    {
        _authorDao = authorDao;
        _addressDao = addressDao;
    }

    public void Execute()
    {
        System.Console.WriteLine("\n--- ADD NEW AUTHOR ---");

        // 1. Podaci o Autoru
        System.Console.Write("First Name: ");
        string fn = System.Console.ReadLine() ?? "";
        System.Console.Write("Last Name: ");
        string ln = System.Console.ReadLine() ?? "";

        DateOnly dob;
        //beskonacno ponavlja u slucaju da korisnik beskonacno mnogo puta pogresi
        while (true)
        {
            System.Console.Write("Date of Birth (yyyy-mm-dd): ");
            string input = System.Console.ReadLine() ?? "";
            if (DateOnly.TryParse(input, out dob) && dob <= DateOnly.FromDateTime(DateTime.Now))
            {
                break;
            }
            System.Console.WriteLine("Invalid date! Format must be yyyy-mm-dd and cannot be in the future.");
        }

        System.Console.Write("Email: ");
        string email = System.Console.ReadLine() ?? "";

        System.Console.Write("Phone Number: ");
        string phone = System.Console.ReadLine() ?? "";

        System.Console.Write("ID Card Number: ");
        string idCard = System.Console.ReadLine() ?? "";

        int xp;
        while (true)
        {
            System.Console.Write("Years of Experience: ");
            if (int.TryParse(System.Console.ReadLine(), out xp) && xp >= 0)
            {
                break;
            }
            System.Console.WriteLine("Invalid input! Experience must be a positive number.");
        }

        System.Console.WriteLine("\n--- Enter Author's Address ---");
        System.Console.Write("Street: ");
        string street = System.Console.ReadLine() ?? "";
        System.Console.Write("Number: ");
        string number = System.Console.ReadLine() ?? "";
        System.Console.Write("City: ");
        string city = System.Console.ReadLine() ?? "";
        System.Console.Write("Country: ");
        string country = System.Console.ReadLine() ?? "";

        Address newAddr = new Address(street, number, city, country);
        _addressDao.AddAddress(newAddr);

        Author newAuthor = new Author(fn, ln, dob, email, phone, idCard, xp, newAddr);

        _authorDao.AddAuthor(newAuthor);

        System.Console.WriteLine("\nSuccessfully saved Author and their Address!");
    }
}