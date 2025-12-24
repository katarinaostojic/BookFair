using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

using BookFair.Core.Serialization;

namespace BookFair.Core.Models
{
    public enum MembershipStatus { R, //redovan
                                   V //VIP
                                 }
    public class Visitor : ISerializable
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Address Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string MembershipNumberCard { get; set; }
        public int CurrentYearOfMembership { get; set; }
        public MembershipStatus VisitorStatus { get; set; }     
        public double AverageReviewScore { get; set; }

        public List<string> ListOfPurchasedBooks { get; set; }
        public List<string> WishList { get; set; }

        public Visitor()
        {
            ListOfPurchasedBooks = new List<string>();
            WishList = new List<string>();
        }

        public Visitor(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
            ListOfPurchasedBooks = new List<string>();
            WishList = new List<string>();
        }

        
        public void FromCSV(string[] values)
        {
            FirstName = values[0];
            LastName = values[1];
            DateOfBirth = DateTime.Parse(values[2]);
            Address = new Address();
            Address.FromCSV(values[3].Split('|'));
            PhoneNumber = values[4];
            Email = values[5];
            MembershipNumberCard = values[6];
            CurrentYearOfMembership = int.Parse(values[7]);
            VisitorStatus = Enum.Parse<MembershipStatus>(values[8]);
            AverageReviewScore = double.Parse(values[9]);
            ListOfPurchasedBooks = values[10].Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
            WishList = values[11].Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                FirstName,
                LastName,
                DateOfBirth.ToString("yyyy-MM-dd"),
                string.Join("|", Address.ToCSV()),
                PhoneNumber,
                Email,
                MembershipNumberCard,
                CurrentYearOfMembership.ToString(),
                VisitorStatus.ToString(),
                AverageReviewScore.ToString(),
                string.Join(",", ListOfPurchasedBooks),
                string.Join(",", WishList)
            };
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"FIRST NAME: {FirstName}, LAST NAME: {LastName}, MEMBERSHIP: {MembershipNumberCard}, STATUS: {VisitorStatus}, AVERAGE SCORE: {AverageReviewScore}");
            sb.Append(", PURCHASED BOOKS: " + string.Join(", ", ListOfPurchasedBooks));
            sb.Append(", WISHLIST: " + string.Join(", ", WishList));
            return sb.ToString();
        }


        
    }
}
