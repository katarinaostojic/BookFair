using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.AddressCommands;

public class RemoveAddressCommand
{
    private readonly AddressDAO _addressDao;

    public RemoveAddressCommand(AddressDAO addressDao)
    {
        _addressDao = addressDao;
    }

    public void Execute()
    {
        System.Console.Write("Enter ID to remove: ");
        string input = System.Console.ReadLine() ?? "";

        int id;
        bool isNumber = int.TryParse(input, out id);

        if (isNumber)
        {
            Address? removedAddress = _addressDao.RemoveAddress(id);
            if (removedAddress != null)
            {
                System.Console.WriteLine("Successfully removed.");
            }
            else
            {
                System.Console.WriteLine("Address with that ID not found.");
            }
        }
        else
        {
            System.Console.WriteLine("Invalid ID. Please enter a number.");
        }
    }
}