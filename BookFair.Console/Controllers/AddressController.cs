using BookFair.Core.DAO;
using BookFair.Console.Commands.AddressCommands;
using System;

namespace BookFair.Console.Controllers;

public class AddressController
{
    private readonly AddressDAO _addressDao;

    private readonly AddAddressCommand _addCommand;
    private readonly ShowAddressesCommand _showCommand;
    private readonly RemoveAddressCommand _removeCommand;
    private readonly UpdateAddressCommand _updateCommand;

    public AddressController(AddressDAO addressDao)
    {
        _addressDao = addressDao;

        //svaka komadna dobija pristup DAO objektu
        _addCommand = new AddAddressCommand(_addressDao);
        _showCommand = new ShowAddressesCommand(_addressDao);
        _removeCommand = new RemoveAddressCommand(_addressDao);
        _updateCommand = new UpdateAddressCommand(_addressDao);
    }

    public void RunMenu()
    {
        bool exit = false;
        while (!exit)
        {
            System.Console.WriteLine("\n--- ADDRESS MANAGEMENT ---");
            System.Console.WriteLine("1. Show All Addresses");
            System.Console.WriteLine("2. Add New Address");
            System.Console.WriteLine("3. Update Address");
            System.Console.WriteLine("4. Remove Address");
            System.Console.WriteLine("0. Back to main menu");
            System.Console.Write("Select an option: ");

            string choice = System.Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    _showCommand.Execute();
                    break;
                case "2":
                    _addCommand.Execute();
                    break;
                case "3":
                    _updateCommand.Execute();
                    break;
                case "4":
                    _removeCommand.Execute();
                    break;
                case "0":
                    exit = true;
                    break;
                default:
                    System.Console.WriteLine("Invalid option, please try again.");
                    break;
            }
        }
    }
}