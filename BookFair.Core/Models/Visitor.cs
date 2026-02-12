using BookFair.Core.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace BookFair.Core.Models
{
    public enum MembershipStatus { R, //redovan
                                   V //VIP
                                 }
    public class Visitor : ISerializable
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Address Address { get; set; }
        public int AddressId { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string MembershipNumberCard { get; set; }
        public int CurrentYearOfMembership { get; set; }
        public MembershipStatus VisitorStatus { get; set; }     
        public double AverageReviewScore { get; set; }
        public List<Book> ListOfPurchasedBooks { get; set; }
        public List<Book> WishList { get; set; }

        public Visitor()
        {
            Id = -1;
            FirstName = string.Empty;
            LastName = string.Empty;
            DateOfBirth = DateOnly.MinValue;
            Address = null;
            PhoneNumber = string.Empty;
            Email = string.Empty;
            MembershipNumberCard = string.Empty;
            CurrentYearOfMembership = 0;
            VisitorStatus = MembershipStatus.R;
            AverageReviewScore = 0;
            ListOfPurchasedBooks = new List<Book>();
            WishList = new List<Book>();
        }

        public Visitor(int id, string firstName, string lastName, DateOnly dob, int addressid, string phone, string email,
                        string mnc, int cyom, MembershipStatus ms, double ars)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dob;
            Address = null;
            AddressId = addressid;
            PhoneNumber = phone;
            Email = email;
            MembershipNumberCard = mnc;
            CurrentYearOfMembership = cyom;
            VisitorStatus = ms;
            AverageReviewScore = ars;
            ListOfPurchasedBooks = new List<Book>();
            WishList = new List<Book>();
        }

        public Visitor(string firstName, string lastName, DateOnly dob, int addressid, string phone, string email,
                        string mnc, int cyom, MembershipStatus ms, double ars)
        {
            Id = -1;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dob;
            Address = null;
            AddressId = addressid;
            PhoneNumber = phone;
            Email = email;
            MembershipNumberCard = mnc;
            CurrentYearOfMembership = cyom;
            VisitorStatus = ms;
            AverageReviewScore = ars;
            ListOfPurchasedBooks = new List<Book>();
            WishList = new List<Book>();
        }

        public Visitor(string firstName, string lastName, DateOnly dob, Address ast, int addressid, string phone, string email,
                        string mnc, int cyom, MembershipStatus ms, double ars)
        {
            Id = -1;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dob;
            Address = ast;
            AddressId = addressid;
            PhoneNumber = phone;
            Email = email;
            MembershipNumberCard = mnc;
            CurrentYearOfMembership = cyom;
            VisitorStatus = ms;
            AverageReviewScore = ars;
            ListOfPurchasedBooks = new List<Book>();
            WishList = new List<Book>();
        }

        public string[] ToCSV()
        {
            string statusTemp;
            if (VisitorStatus == MembershipStatus.R)
                statusTemp = "R";
            else
                statusTemp = "V";

            string[] csvValues =
            {
                Id.ToString(),
                FirstName,
                LastName,
                DateOfBirth.ToString("yyyy-MM-dd"),
                AddressId.ToString(),
                PhoneNumber,
                Email,
                MembershipNumberCard.ToString(),
                CurrentYearOfMembership.ToString(),
                statusTemp,
                AverageReviewScore.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            FirstName = values[1];
            LastName = values[2];
            DateOfBirth = DateOnly.Parse(values[3]);
            AddressId = int.Parse(values[4]);
            PhoneNumber = values[5];
            Email = values[6];
            MembershipNumberCard = values[7];
            CurrentYearOfMembership = int.Parse(values[8]);
            if (values[9] == "R")
                VisitorStatus = MembershipStatus.R;
            else
                VisitorStatus = MembershipStatus.V;
            AverageReviewScore = double.Parse(values[10]);
        }

        public override string ToString()
        {
            string statusTemp;
            if (VisitorStatus == MembershipStatus.R)
                statusTemp = "R";
            else
                statusTemp = "V";

            StringBuilder sb = new StringBuilder();
            sb.Append($"Id: {Id}\n");
            sb.AppendLine($"First Name: {FirstName}\n");
            sb.AppendLine($"Last Name: {LastName}\n");
            sb.AppendLine($"Date of Birth: {DateOfBirth:yyyy-MM-dd}\n");
            if (Address != null)
            {
                sb.Append($"Address: {Address.Street} {Address.Number}, {Address.City}, {Address.Country} \n");
            }
            else
            {
                sb.Append($"Authors address cannot be found \n");
            }
            sb.AppendLine($"Phone: {PhoneNumber}\n");
            sb.AppendLine($"Email: {Email}\n");
            sb.AppendLine($"Membership Number: {MembershipNumberCard}\n");
            sb.AppendLine($"Year of Membership: {CurrentYearOfMembership}\n");
            sb.AppendLine($"Status: {statusTemp}\n");
            sb.AppendLine($"Average Score: {AverageReviewScore}\n");
            sb.AppendLine($"Purchased Books: ");
            if (ListOfPurchasedBooks != null && ListOfPurchasedBooks.Count > 0)
            {
                sb.Append(string.Join(", ", ListOfPurchasedBooks.Select(b => b.Title)));
            }
            else
            {
                sb.Append("There is no books! \n");
            }
            sb.Append($"\nWishlists: {WishList.Count} \n");
            return sb.ToString();
        }


        
    }
}
