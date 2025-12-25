using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.AuthorCommands;

public class UpdateAuthorCommand
{
    private readonly AuthorDAO _authorDao;
    private readonly AddressDAO _addressDao;

    public UpdateAuthorCommand(AuthorDAO authorDao, AddressDAO addressDao)
    {
        _authorDao = authorDao;
        _addressDao = addressDao;
    }

    public void Execute()
    {
        System.Console.Write("Enter Author ID to update: ");
        string inputId = System.Console.ReadLine() ?? "";

        int id;
        if (int.TryParse(inputId, out id))
        {
            var allAuthors = _authorDao.GetAllAuthors();
            Author? oldAuthor = allAuthors.Find(a => a.Id == id);

            if (oldAuthor == null)
            {
                System.Console.WriteLine("Author not found.");
                return;
            }

            System.Console.WriteLine("Enter new info (or press Enter to keep old):");

            System.Console.Write($"New First Name [{oldAuthor.FirstName}]: ");
            string firstName = System.Console.ReadLine() ?? "";
            if (string.IsNullOrEmpty(firstName)) { firstName = oldAuthor.FirstName; }

            System.Console.Write($"New Last Name [{oldAuthor.LastName}]: ");
            string lastName = System.Console.ReadLine() ?? "";
            if (string.IsNullOrEmpty(lastName)) { lastName = oldAuthor.LastName; }

            System.Console.Write($"New Date of Birth [{oldAuthor.DateOfBirth:yyyy-MM-dd}]: ");
            string dobInput = System.Console.ReadLine() ?? "";
            DateTime dob = string.IsNullOrEmpty(dobInput) ? oldAuthor.DateOfBirth : DateTime.Parse(dobInput);

            System.Console.Write($"New Email [{oldAuthor.Email}]: ");
            string email = System.Console.ReadLine() ?? "";
            if (string.IsNullOrEmpty(email)) { email = oldAuthor.Email; }

            System.Console.Write($"New Phone Number [{oldAuthor.PhoneNumber}]: ");
            string phone = System.Console.ReadLine() ?? "";
            if (string.IsNullOrEmpty(phone)) { phone = oldAuthor.PhoneNumber; }

            System.Console.Write($"New ID Card Number [{oldAuthor.IdCardNumber}]: ");
            string idCard = System.Console.ReadLine() ?? "";
            if (string.IsNullOrEmpty(idCard)) { idCard = oldAuthor.IdCardNumber; }

            System.Console.Write($"New Years of Experience [{oldAuthor.YearsOfExperience}]: ");
            string xpInput = System.Console.ReadLine() ?? "";
            int xp = string.IsNullOrEmpty(xpInput) ? oldAuthor.YearsOfExperience : int.Parse(xpInput);

            System.Console.WriteLine("\nAvailable Addresses:");
            foreach (var addr in _addressDao.GetAllAddresses())
            {
                System.Console.WriteLine($"{addr.Id}: {addr.Street}, {addr.City}");
            }
            System.Console.Write($"New Address ID [{oldAuthor.AddressId}]: ");
            string addrIdInput = System.Console.ReadLine() ?? "";
            int addressId = string.IsNullOrEmpty(addrIdInput) ? oldAuthor.AddressId : int.Parse(addrIdInput);

            _authorDao.UpdateAuthor(id, firstName, lastName, dob, email, phone, idCard, xp, addressId);
            System.Console.WriteLine("Author updated!");
        }
        else
        {
            System.Console.WriteLine("Invalid ID format.");
        }
    }
}