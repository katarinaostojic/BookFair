using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.AddressCommands;

public class ShowAddressesCommand
{
    private readonly AddressDAO _addressDao;

    public ShowAddressesCommand(AddressDAO addressDao)
    {
        _addressDao = addressDao;
    }

    public void Execute()
    {
        List<Address> addresses = _addressDao.GetAllAddresses();

        if (addresses.Count == 0)
        {
            System.Console.WriteLine("No addresses found in the system.");
            return;
        }

        System.Console.WriteLine("\n--- List of All Addresses ---");
        foreach (Address address in addresses)
        {
            System.Console.WriteLine(address.ToString());
            System.Console.WriteLine("-----------------------------------");
        }
    }
}