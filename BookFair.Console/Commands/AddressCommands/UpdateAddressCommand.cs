using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.AddressCommands;

public class UpdateAddressCommand
{
    private readonly AddressDAO _addressDao;

    public UpdateAddressCommand(AddressDAO addressDao)
    {
        _addressDao = addressDao;
    }

    public void Execute()
    {
        System.Console.Write("Enter ID to update: ");
        string inputId = System.Console.ReadLine() ?? "";

        int id;
        if (int.TryParse(inputId, out id))
        {
            Address? oldAddress = _addressDao.getAddressId(id);
            if (oldAddress == null)
            {
                System.Console.WriteLine("Address not found.");
                return;
            }

            System.Console.WriteLine("Enter new info (or press Enter to keep old):");

            System.Console.Write($"New Street [{oldAddress.Street}]: ");
            string street = System.Console.ReadLine() ?? "";
            if (string.IsNullOrEmpty(street)) { street = oldAddress.Street; }

            System.Console.Write($"New Number [{oldAddress.Number}]: ");
            string number = System.Console.ReadLine() ?? "";
            if (string.IsNullOrEmpty(number)) { number = oldAddress.Number; }

            System.Console.Write($"New City [{oldAddress.City}]: ");
            string city = System.Console.ReadLine() ?? "";
            if (string.IsNullOrEmpty(city)) { city = oldAddress.City; }

            System.Console.Write($"New Country [{oldAddress.Country}]: ");
            string country = System.Console.ReadLine() ?? "";
            if (string.IsNullOrEmpty(country)) { country = oldAddress.Country; }

            _addressDao.UpdateAddress(id, street, number, city, country);
            System.Console.WriteLine("\nAddress updated successfully!");
        }
    }
}