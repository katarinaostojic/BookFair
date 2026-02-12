using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.VisitorCommands
{
    public class AddVisitorCommand
    {
        private readonly VisitorDAO _visitorDao;
        private readonly AddressDAO _addressDao;

        public AddVisitorCommand(VisitorDAO visitorDao, AddressDAO addressDao)
        {
            _visitorDao = visitorDao;
            _addressDao = addressDao;
        }

        public void Execute()
        {
            System.Console.WriteLine("\n--- ADD NEW VISITOR ---");

            System.Console.Write("First Name: ");
            string fn = System.Console.ReadLine() ?? "";
            System.Console.Write("Last Name: ");
            string ln = System.Console.ReadLine() ?? "";

            DateOnly dob;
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

            System.Console.Write("Phone Number: ");
            string phone = System.Console.ReadLine() ?? "";

            System.Console.Write("Email: ");
            string email = System.Console.ReadLine() ?? "";

            /*int mncInt;
            while (true)
            {
                System.Console.Write("Membership Card Number: ");
                if (int.TryParse(System.Console.ReadLine(), out mncInt) && mncInt > 0)
                {
                    break;
                }
                System.Console.WriteLine("Error! Membership card number must be a positive integer.");
            }*/

            System.Console.Write("Membership Card Number: ");
            string mnc = System.Console.ReadLine() ?? "";

            int cyom;
            while (true)
            {
                System.Console.Write("Current Year of Membership: ");
                if (int.TryParse(System.Console.ReadLine(), out cyom) && cyom > 0)
                {
                    break;
                }
                System.Console.WriteLine("Error! Current year of membership must be a positive number.");
            }

            MembershipStatus status;
            while (true)
            {
                System.Console.Write("Status (R - Regular, V - VIP): ");
                string statusInput = System.Console.ReadLine()?.ToUpper() ?? "";
                if (statusInput == "R")
                {
                    status = MembershipStatus.R;
                    break;
                }
                else if (statusInput == "V")
                {
                    status = MembershipStatus.V;
                    break;
                }
                System.Console.WriteLine("Error! Status must be either 'R' or 'V'.");
            }

            //System.Console.Write("Average Review Score: ");
            //double ars = double.Parse(System.Console.ReadLine() ?? "0");

            System.Console.WriteLine("\n--- Enter Visitor's Address ---");
            System.Console.Write("Street: ");
            string street = System.Console.ReadLine() ?? "";
            System.Console.Write("Number: ");
            string number = System.Console.ReadLine() ?? "";
            System.Console.Write("City: ");
            string city = System.Console.ReadLine() ?? "";
            System.Console.Write("Country: ");
            string country = System.Console.ReadLine() ?? "";



            Address newAddr = new Address(-1, street, number, city, country);
            _addressDao.AddAddress(newAddr);

            Visitor newVisitor = new Visitor(fn, ln, dob, newAddr.Id, phone, email, mnc, cyom, status, 0.0);

            _visitorDao.AddVisitor(newVisitor);

            System.Console.WriteLine("\nSuccessfully saved Visitor and their Address!");
        }
    }
}
