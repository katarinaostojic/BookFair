using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using BookFair.Core.Models;

namespace BookFair.WPF.DTO
{
    public class VisitorDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }

        private string firstName;
        public string FirstName
        {
            get => firstName;
            set { if (value != firstName) { firstName = value; OnPropertyChanged(); } }
        }

        private string lastName;
        public string LastName
        {
            get => lastName;
            set { if (value != lastName) { lastName = value; OnPropertyChanged(); } }
        }

        private DateTime? dateOfBirth = null;
        public DateTime? DateOfBirth
        {
            get => dateOfBirth;
            set { if (value != dateOfBirth) { dateOfBirth = value; OnPropertyChanged(); } }
        }
        private string email = string.Empty;
        public string Email
        {
            get => email;
            set { if (value != email) { email = value; OnPropertyChanged(); } }
        }
        private string phoneNumber = string.Empty;
        public string PhoneNumber
        {
            get => phoneNumber;
            set { if (value != phoneNumber) { phoneNumber = value; OnPropertyChanged(); } }
        }

        private string membershipCardNumber;
        public string MembershipCardNumber
        {
            get => membershipCardNumber;
            set { if (value != membershipCardNumber) { membershipCardNumber = value; OnPropertyChanged(); } }
        }

        private string currentYearOfMembership = "1";
        public string CurrentYearOfMembership
        {
            get => currentYearOfMembership;
            set { if (value != currentYearOfMembership) { currentYearOfMembership = value; OnPropertyChanged(); } }
        }
        //public MembershipStatus VisitorStatus { get; set; } = MembershipStatus.R;
        private MembershipStatus _visitorStatus;

        public MembershipStatus VisitorStatus
        {
            get => _visitorStatus;
            set
            {
                if (_visitorStatus != value)
                {
                    _visitorStatus = value;
                    OnPropertyChanged(nameof(VisitorStatus)); // Ključno da XAML Trigger odreaguje
                }
            }
        }


        private string street;
        public string Street { get => street; set { street = value; OnPropertyChanged(); } }

        private string number;
        public string Number { get => number; set { number = value; OnPropertyChanged(); } }

        private string city;
        public string City { get => city; set { city = value; OnPropertyChanged(); } }

        public string Country { get; set; }

        // Validacija

        private readonly Regex _stringRegex = new Regex(@"^[A-ZŠĐČĆŽ][a-zšđčćž]*( [A-ZŠĐČĆŽ][a-zšđčćž]*)*$");
        private readonly Regex _emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private readonly Regex _phoneRegex = new Regex(@"^0\d{2}/\d{3}-\d{3,4}$");
        private readonly Regex _cardNumberRegex = new Regex(@"^[A-Z]{2}-[0-9]+-[0-9]+$"); // Samo brojevi za člansku kartu
        public string Error => null;
        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(FirstName))
                {
                    if (string.IsNullOrWhiteSpace(FirstName)) return "Ime je obavezno!";
                    if (!_stringRegex.IsMatch(FirstName)) return "Ime: prvo veliko slovo, samo slova.";
                }
                else if (columnName == nameof(LastName))
                {
                    if (string.IsNullOrWhiteSpace(LastName)) return "Prezime je obavezno!";
                    if (!_stringRegex.IsMatch(LastName)) return "Prezime: prvo veliko slovo, samo slova.";
                }
                else if (columnName == nameof(DateOfBirth))
                {
                    if (DateOfBirth == null) return "Unesite datum rođenja!";
                    if (DateOfBirth.Value.Date > DateTime.Today) return "Datum rođenja ne sme biti u budućnosti!";
                }
                else if (columnName == nameof(Email))
                {
                    if (string.IsNullOrWhiteSpace(Email)) return "E-mail je obavezan!";
                    if (!_emailRegex.IsMatch(Email)) return "Format: primer@gmail.com";
                }
                else if (columnName == nameof(PhoneNumber))
                {
                    if (string.IsNullOrWhiteSpace(PhoneNumber)) return "Telefon je obavezan!";
                    if (!_phoneRegex.IsMatch(PhoneNumber)) return "Format: 0xx/xxx-xxx";
                }
                else if (columnName == nameof(MembershipCardNumber))
                {
                    if (string.IsNullOrWhiteSpace(MembershipCardNumber)) return "Broj članske karte je obavezan!";
                    if (!_cardNumberRegex.IsMatch(MembershipCardNumber)) return "Trazeni format: CK-x-godina";
                }
                else if (columnName == nameof(CurrentYearOfMembership))
                {
                    if (string.IsNullOrWhiteSpace(CurrentYearOfMembership)) return "Unesite godinu članstva!";
                    if (!int.TryParse(CurrentYearOfMembership, out int staz)) return "Mora biti broj!";
                    if (staz < 0) return "Staž ne može biti negativan!";

                    if (DateOfBirth.HasValue)
                    {
                        int godineZivota = DateTime.Today.Year - DateOfBirth.Value.Year;
                        if (DateOfBirth.Value.Date > DateTime.Today.AddYears(-godineZivota)) godineZivota--;

                        if (staz > godineZivota)
                            return $"Ne može biti član {staz} god, nema toliko godina!";
                    }
                }
                else if (columnName == nameof(Street))
                {
                    if (string.IsNullOrWhiteSpace(Street)) return "Ulica je obavezna!";
                }
                else if (columnName == nameof(City))
                {
                    if (string.IsNullOrWhiteSpace(City)) return "Grad je obavezan!";
                }
                else if (columnName == nameof(Number))
                {
                    if (string.IsNullOrWhiteSpace(Number)) return "Broj je obavezan!";
                }

                return null;
            }
        }

        private readonly string[] _validatedProperties = {
            nameof(FirstName), nameof(LastName), nameof(DateOfBirth),
            nameof(Email), nameof(PhoneNumber), nameof(MembershipCardNumber),
            nameof(CurrentYearOfMembership), nameof(Street), nameof(City), nameof(Number)
        };

        public bool IsValid => _validatedProperties.All(p => this[p] == null);

        public VisitorDTO() { }

        public VisitorDTO(Visitor v)
        {
            Id = v.Id;
            FirstName = v.FirstName;
            LastName = v.LastName;
            DateOfBirth = v.DateOfBirth.ToDateTime(TimeOnly.MinValue);
            Email = v.Email;
            PhoneNumber = v.PhoneNumber;
            MembershipCardNumber = v.MembershipNumberCard; // Konverzija
            CurrentYearOfMembership = v.CurrentYearOfMembership.ToString();
            VisitorStatus = v.VisitorStatus;

            if (v.Address != null)
            {
                Street = v.Address.Street;
                Number = v.Address.Number;
                City = v.Address.City;
                Country = v.Address.Country;
            }
        }

        public Visitor ToVisitor(int addressId)
        {
                return new Visitor(
                Id,
                FirstName,
                LastName,
                DateOnly.FromDateTime(DateOfBirth ?? DateTime.Now),
                addressId,
                PhoneNumber,
                Email,
                MembershipCardNumber,
                int.Parse(CurrentYearOfMembership),
                VisitorStatus,
                0 // Bonus bodovi inicijalno 0
            );
        }

        public Address ToAddress() => new Address(Street, Number, City, Country);

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsValid)));
            if (name == nameof(DateOfBirth))
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentYearOfMembership)));
            }
        }
    }
}

