using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.VisitorCommands
{
    internal class UpdateVisitorCommand
    {
        private readonly VisitorDAO _visitorDao;
        private readonly AddressDAO _addressDao;

        public UpdateVisitorCommand(VisitorDAO visitorDao, AddressDAO addressDao)
        {
            _visitorDao = visitorDao;
            _addressDao = addressDao;
        }

        public void Execute()
        {
            System.Console.Write("Enter Visitor ID to update: ");
            string inputId = System.Console.ReadLine() ?? "";

            int id;
            if (int.TryParse(inputId, out id))
            {
                var allVisitors = _visitorDao.getAllVisitors();
                Visitor? oldVisitor = allVisitors.Find(v => v.Id == id);

                if (oldVisitor == null)
                {
                    System.Console.WriteLine("Visitor not found.");
                    return;
                }

                System.Console.WriteLine("Enter new info (or press Enter to keep old):");

                System.Console.Write($"New First Name [{oldVisitor.FirstName}]: ");
                string firstName = System.Console.ReadLine() ?? "";
                if (string.IsNullOrEmpty(firstName)) { firstName = oldVisitor.FirstName; }

                System.Console.Write($"New Last Name [{oldVisitor.LastName}]: ");
                string lastName = System.Console.ReadLine() ?? "";
                if (string.IsNullOrEmpty(lastName)) { lastName = oldVisitor.LastName; }

                DateOnly dob = oldVisitor.DateOfBirth;
                while (true)
                {
                    System.Console.Write($"New Date of Birth [{oldVisitor.DateOfBirth:yyyy-MM-dd}]: ");
                    string dobInput = System.Console.ReadLine() ?? "";
                    if (string.IsNullOrEmpty(dobInput)) break;

                    if (DateOnly.TryParse(dobInput, out DateOnly newDob) && newDob <= DateOnly.FromDateTime(DateTime.Now))
                    {
                        dob = newDob;
                        break;
                    }
                    System.Console.WriteLine("Invalid format! Use yyyy-mm-dd and avoid future dates.");
                }

                System.Console.Write($"New Phone Number [{oldVisitor.PhoneNumber}]: ");
                string phone = System.Console.ReadLine() ?? "";
                if (string.IsNullOrEmpty(phone)) { phone = oldVisitor.PhoneNumber; }

                System.Console.Write($"New Email [{oldVisitor.Email}]: ");
                string email = System.Console.ReadLine() ?? "";
                if (string.IsNullOrEmpty(email)) { email = oldVisitor.Email; }

                /*int mnc = oldVisitor.MembershipNumberCard;
                while (true)
                {
                    System.Console.Write($"New Membership Card [{oldVisitor.MembershipNumberCard}]: ");
                    string mncInput = System.Console.ReadLine() ?? "";
                    if (string.IsNullOrEmpty(mncInput)) break;

                    if (int.TryParse(mncInput, out int newMnc) && newMnc > 0)
                    {
                        mnc = newMnc;
                        break;
                    }
                    System.Console.WriteLine("Error! Membership card number must be a positive integer.");
                }*/

                System.Console.Write($"New Membership Card [{oldVisitor.MembershipNumberCard}]: ");
                string mnc = System.Console.ReadLine() ?? "";
                if (string.IsNullOrEmpty(mnc)) { mnc = oldVisitor.MembershipNumberCard; }


                int cyom = oldVisitor.CurrentYearOfMembership;
                while (true)
                {
                    System.Console.Write($"New Year of Membership [{oldVisitor.CurrentYearOfMembership}]: ");
                    string cyomInput = System.Console.ReadLine() ?? "";
                    if (string.IsNullOrEmpty(cyomInput)) break;

                    if (int.TryParse(cyomInput, out int newCyom) && newCyom > 0)
                    {
                        cyom = newCyom;
                        break;
                    }
                    System.Console.WriteLine("Invalid input! Year must be a positive number.");
                }

                MembershipStatus status = oldVisitor.VisitorStatus;
                while (true)
                {
                    System.Console.Write($"New Status (R - Regular, V - VIP) [{oldVisitor.VisitorStatus}]: ");
                    string statusInput = System.Console.ReadLine()?.ToUpper() ?? "";
                    if (string.IsNullOrEmpty(statusInput)) break;

                    if (statusInput == "R") { status = MembershipStatus.R; break; }
                    if (statusInput == "V") { status = MembershipStatus.V; break; }

                    System.Console.WriteLine("Error! Status must be either 'R' or 'V'.");
                }

                System.Console.Write($"New Average Score [{oldVisitor.AverageReviewScore}]: ");
                string arsInput = System.Console.ReadLine() ?? "";
                double ars = string.IsNullOrEmpty(arsInput) ? oldVisitor.AverageReviewScore : double.Parse(arsInput);

                System.Console.WriteLine("\nAvailable Addresses:");
                _addressDao.GetAllAddresses().ForEach(a => System.Console.WriteLine($"{a.Id}: {a.Street}, {a.City}"));

                int addressId = oldVisitor.AddressId;
                while (true)
                {
                    System.Console.Write($"New Address ID [{oldVisitor.AddressId}]: ");
                    string addrIdInput = System.Console.ReadLine() ?? "";
                    if (string.IsNullOrEmpty(addrIdInput)) break;

                    if (int.TryParse(addrIdInput, out int newAddrId) && _addressDao.getAddressId(newAddrId) != null)
                    {
                        addressId = newAddrId;
                        break;
                    }
                    System.Console.WriteLine("Invalid Address ID or address not found.");
                }


                _visitorDao.EditVisitor(id, firstName, lastName, dob, addressId, phone, email, mnc, cyom, status, ars);
                System.Console.WriteLine("\nVisitor updated successfully!");
            }
            else
            {
                System.Console.WriteLine("Invalid ID format.");
            }
        }
    }
}
