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

                System.Console.Write($"New Date of Birth [{oldVisitor.DateOfBirth:yyyy-MM-dd}]: ");
                string dobInput = System.Console.ReadLine() ?? "";
                DateTime dob = string.IsNullOrEmpty(dobInput) ? oldVisitor.DateOfBirth : DateTime.Parse(dobInput);

                System.Console.Write($"New Phone Number [{oldVisitor.PhoneNumber}]: ");
                string phone = System.Console.ReadLine() ?? "";
                if (string.IsNullOrEmpty(phone)) { phone = oldVisitor.PhoneNumber; }

                System.Console.Write($"New Email [{oldVisitor.Email}]: ");
                string email = System.Console.ReadLine() ?? "";
                if (string.IsNullOrEmpty(email)) { email = oldVisitor.Email; }

                System.Console.Write($"New Membership Card [{oldVisitor.MembershipNumberCard}]: ");
                string mnc = System.Console.ReadLine() ?? "";
                if (string.IsNullOrEmpty(mnc)) { mnc = oldVisitor.MembershipNumberCard; }

                System.Console.Write($"New Year of Membership [{oldVisitor.CurrentYearOfMembership}]: ");
                string cyomInput = System.Console.ReadLine() ?? "";
                int cyom = string.IsNullOrEmpty(cyomInput) ? oldVisitor.CurrentYearOfMembership : int.Parse(cyomInput);

                System.Console.Write($"New Status (R/V) [{oldVisitor.VisitorStatus}]: ");
                string statusInput = System.Console.ReadLine()?.ToUpper() ?? "";
                MembershipStatus status = string.IsNullOrEmpty(statusInput) ? oldVisitor.VisitorStatus : (statusInput == "V" ? MembershipStatus.V : MembershipStatus.R);

                System.Console.Write($"New Average Score [{oldVisitor.AverageReviewScore}]: ");
                string arsInput = System.Console.ReadLine() ?? "";
                double ars = string.IsNullOrEmpty(arsInput) ? oldVisitor.AverageReviewScore : double.Parse(arsInput);

                System.Console.WriteLine("\nAvailable Addresses:");
                foreach (var addr in _addressDao.GetAllAddresses())
                {
                    System.Console.WriteLine($"{addr.Id}: {addr.Street}, {addr.City}");
                }
                System.Console.Write($"New Address ID [{oldVisitor.AddressId}]: ");
                string addrIdInput = System.Console.ReadLine() ?? "";
                int addressId = string.IsNullOrEmpty(addrIdInput) ? oldVisitor.AddressId : int.Parse(addrIdInput);

                Address selectedAddress = _addressDao.getAddressId(addressId);

                _visitorDao.EditVisitor(id, firstName, lastName, dob, selectedAddress, phone, email, mnc, cyom, status, (int)ars);
                System.Console.WriteLine("Visitor updated!");
            }
            else
            {
                System.Console.WriteLine("Invalid ID format.");
            }
        }
    }
}
