using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using BookFair.Core.Models;
using BookFair.WPF.Localization;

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

        // UNIQUE hook (WPF side sets this)
        public Func<int, string, bool>? MembershipCardExists { get; set; }

        private string currentYearOfMembership = "1";
        public string CurrentYearOfMembership
        {
            get => currentYearOfMembership;
            set { if (value != currentYearOfMembership) { currentYearOfMembership = value; OnPropertyChanged(); } }
        }

        private MembershipStatus _visitorStatus;
        public MembershipStatus VisitorStatus
        {
            get => _visitorStatus;
            set
            {
                if (_visitorStatus != value)
                {
                    _visitorStatus = value;
                    OnPropertyChanged(nameof(VisitorStatus));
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
        private readonly Regex _cardNumberRegex = new Regex(@"^[A-Z]{2}-[0-9]+-[0-9]+$");
        private readonly Regex _addressNumberRegex = new Regex(@"^[1-9][0-9]*[a-zA-Z]?$");

        public string Error => null;

        private string T(string key) => TranslationSource.Instance[key];

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(FirstName))
                {
                    if (string.IsNullOrWhiteSpace(FirstName)) return T("Validation_Required_FirstName");
                    if (!_stringRegex.IsMatch(FirstName)) return T("Validation_FirstName_Format");
                }
                else if (columnName == nameof(LastName))
                {
                    if (string.IsNullOrWhiteSpace(LastName)) return T("Validation_Required_LastName");
                    if (!_stringRegex.IsMatch(LastName)) return T("Validation_LastName_Format");
                }
                else if (columnName == nameof(DateOfBirth))
                {
                    if (DateOfBirth == null) return T("Validation_Required_DateOfBirth");
                    if (DateOfBirth.Value.Date > DateTime.Today) return T("Validation_DateOfBirth_Future");
                }
                else if (columnName == nameof(Email))
                {
                    if (string.IsNullOrWhiteSpace(Email)) return T("Validation_Required_Email");
                    if (!_emailRegex.IsMatch(Email)) return T("Validation_Email_Format");
                }
                else if (columnName == nameof(PhoneNumber))
                {
                    if (string.IsNullOrWhiteSpace(PhoneNumber)) return T("Validation_Required_Phone");
                    if (!_phoneRegex.IsMatch(PhoneNumber)) return T("Validation_Phone_Format");
                }
                else if (columnName == nameof(MembershipCardNumber))
                {
                    if (string.IsNullOrWhiteSpace(MembershipCardNumber)) return T("Validation_Required_MembershipCard");
                    if (!_cardNumberRegex.IsMatch(MembershipCardNumber)) return T("Validation_MembershipCard_Format");

                    // UNIQUE
                    if (MembershipCardExists != null && MembershipCardExists(Id, MembershipCardNumber))
                        return T("Err_Unique_MembershipCard");
                }
                else if (columnName == nameof(CurrentYearOfMembership))
                {
                    if (string.IsNullOrWhiteSpace(CurrentYearOfMembership)) return T("Validation_Required_MembershipYear");
                    if (!int.TryParse(CurrentYearOfMembership, out int staz)) return T("Validation_MembershipYear_NotNumber");
                    if (staz < 0) return T("Validation_MembershipYear_Negative");

                    if (DateOfBirth.HasValue)
                    {
                        int godineZivota = DateTime.Today.Year - DateOfBirth.Value.Year;
                        if (DateOfBirth.Value.Date > DateTime.Today.AddYears(-godineZivota)) godineZivota--;
                        if (staz > godineZivota)
                            return string.Format(T("Validation_MembershipYear_TooOld"), staz);
                    }
                }
                else if (columnName == nameof(Street))
                {
                    if (string.IsNullOrWhiteSpace(Street)) return T("Validation_Required_Street");
                }
                else if (columnName == nameof(City))
                {
                    if (string.IsNullOrWhiteSpace(City)) return T("Validation_Required_City");
                }
                else if (columnName == nameof(Number))
                {
                    if (string.IsNullOrWhiteSpace(Number)) return T("Validation_Required_Number");
                    if (!_addressNumberRegex.IsMatch(Number)) return T("Validation_Number_Format");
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

        private void RefreshValidation()
        {
            foreach (var prop in _validatedProperties)
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsValid)));
        }

        public VisitorDTO()
        {
            TranslationSource.Instance.PropertyChanged += (_, __) => RefreshValidation();
        }

        public VisitorDTO(Visitor v) : this()
        {
            Id = v.Id;
            FirstName = v.FirstName;
            LastName = v.LastName;
            DateOfBirth = v.DateOfBirth.ToDateTime(TimeOnly.MinValue);
            Email = v.Email;
            PhoneNumber = v.PhoneNumber;
            MembershipCardNumber = v.MembershipNumberCard;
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
                0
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