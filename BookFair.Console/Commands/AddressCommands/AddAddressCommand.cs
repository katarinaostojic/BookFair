using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.AddressCommands;
public class AddAddressCommand
{
    private readonly AddressDAO _addressDao;
    public AddAddressCommand(AddressDAO addressDao)
    {
        _addressDao = addressDao;
    }

    public void Execute()
    {
        System.Console.WriteLine("\n--- Add New Address ---");

        System.Console.Write("Street: ");
        string street = System.Console.ReadLine() ?? string.Empty;

        System.Console.Write("Number: ");
        string number = System.Console.ReadLine() ?? string.Empty;

        System.Console.Write("City: ");
        string city = System.Console.ReadLine() ?? string.Empty;

        System.Console.Write("Country: ");
        string country = System.Console.ReadLine() ?? string.Empty;

        //stavlja podatke u objekat
        Address newAddress = new Address(street, number, city, country);

        //dao uzima i upisuje u csv fajl
        _addressDao.AddAddress(newAddress);

        System.Console.WriteLine("Address successfully saved!");
    }
}
