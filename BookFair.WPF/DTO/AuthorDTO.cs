using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using BookFair.Core.Models;
using BookFair.WPF.Localization;

namespace BookFair.WPF.DTO
{
    public class AuthorDTO : INotifyPropertyChanged, IDataErrorInfo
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

        private DateTime? dateOfBirth;
        public DateTime? DateOfBirth
        {
            get => dateOfBirth;
            set { if (value != dateOfBirth) { dateOfBirth = value; OnPropertyChanged(); } }
        }

        private string phoneNumber;
        public string PhoneNumber
        {
            get => phoneNumber;
            set { if (value != phoneNumber) { phoneNumber = value; OnPropertyChanged(); } }
        }

        private string email;
        public string Email
        {
            get => email;
            set { if (value != email) { email = value; OnPropertyChanged(); } }
        }

        private string idCardNumber;
        public string IdCardNumber
        {
            get => idCardNumber;
            set { if (value != idCardNumber) { idCardNumber = value; OnPropertyChanged(); } }
        }

        // BITNO: string da ne bi pucao WPF konverter kad je prazno
        private string yearsOfExperience;
        public string YearsOfExperience
        {
            get => yearsOfExperience;
            set { if (value != yearsOfExperience) { yearsOfExperience = value; OnPropertyChanged(); } }
        }

        // Adresa
        private string street;
        public string Street
        {
            get => street;
            set { if (value != street) { street = value; OnPropertyChanged(); } }
        }

        private string number;
        public string Number
        {
            get => number;
            set { if (value != number) { number = value; OnPropertyChanged(); } }
        }

        private string city;
        public string City
        {
            get => city;
            set { if (value != city) { city = value; OnPropertyChanged(); } }
        }

        private string country;
        public string Country
        {
            get => country;
            set { if (value != country) { country = value; OnPropertyChanged(); } }
        }

        // validacija
        private readonly Regex _stringRegex = new Regex(@"^[A-ZŠĐČĆŽ][a-zA-ZŠĐČĆŽšđčćž]*$");
        private readonly Regex _phoneRegex = new Regex(@"^0[0-9]{2}/[0-9]{3}-[0-9]{3,4}$");
        private readonly Regex _emailRegex = new Regex(@"^[a-zA-Z0-9\._-]+@[a-zA-Z0-9\.-]+\.[a-zA-Z]{2,}$");
        private readonly Regex _idCardRegex = new Regex(@"^[0-9]{9}$");
        private readonly Regex _addressNumberRegex = new Regex(@"^[1-9][0-9]*[a-zA-Z]?$");

        public string Error => null;

        private string T(string key) => TranslationSource.Instance[key];

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(FirstName))
                {
                    if (string.IsNullOrWhiteSpace(FirstName)) return T("Val_Author_FirstName_Required");
                    if (!_stringRegex.IsMatch(FirstName)) return T("Val_Author_FirstName_Format");
                }
                else if (columnName == nameof(LastName))
                {
                    if (string.IsNullOrWhiteSpace(LastName)) return T("Val_Author_LastName_Required");
                    if (!_stringRegex.IsMatch(LastName)) return T("Val_Author_LastName_Format");
                }
                else if (columnName == nameof(DateOfBirth))
                {
                    if (DateOfBirth == null)
                        return T("Val_Author_Dob_Required");

                    if (DateOfBirth.Value.Date > DateTime.Today)
                        return T("Val_Author_Dob_Future");
                }
                else if (columnName == nameof(Email))
                {
                    if (string.IsNullOrWhiteSpace(Email)) return T("Val_Author_Email_Required");
                    if (!_emailRegex.IsMatch(Email)) return T("Val_Author_Email_Format");
                }
                else if (columnName == nameof(PhoneNumber))
                {
                    if (string.IsNullOrWhiteSpace(PhoneNumber)) return T("Val_Author_Phone_Required");
                    if (!_phoneRegex.IsMatch(PhoneNumber)) return T("Val_Author_Phone_Format");
                }
                else if (columnName == nameof(IdCardNumber))
                {
                    if (string.IsNullOrWhiteSpace(IdCardNumber)) return T("Val_Author_IdCard_Required");
                    if (!_idCardRegex.IsMatch(IdCardNumber)) return T("Val_Author_IdCard_Length");
                }
                else if (columnName == nameof(YearsOfExperience))
                {
                    if (string.IsNullOrWhiteSpace(YearsOfExperience))
                        return T("Val_Author_Exp_Required");

                    if (!int.TryParse(YearsOfExperience, out int g))
                        return T("Val_Author_Exp_Number");

                    if (g < 0)
                        return T("Val_Author_Exp_Positive");

                    // iskustvo <= godine zivota validacija
                    if (DateOfBirth != null)
                    {
                        int age = GetAgeInYears(DateOfBirth.Value);
                        if (g > age)
                            return T("Val_Author_Exp_TooHigh");
                    }
                }
                else if (columnName == nameof(Street))
                {
                    if (string.IsNullOrWhiteSpace(Street)) return T("Val_Author_Street_Required");
                }
                else if (columnName == nameof(Number))
                {
                    if (string.IsNullOrWhiteSpace(Number)) return T("Val_Author_Number_Required");
                    if (!_addressNumberRegex.IsMatch(Number)) return T("Val_Author_Number_Format");
                }
                else if (columnName == nameof(City))
                {
                    if (string.IsNullOrWhiteSpace(City)) return T("Val_Author_City_Required");
                }
                else if (columnName == nameof(Country))
                {
                    if (string.IsNullOrWhiteSpace(Country)) return T("Val_Author_Country_Required");
                }

                return null;
            }
        }

        // pomocna funkcija za validaciju iskustvo <= godine zivota validacija
        private int GetAgeInYears(DateTime dob)
        {
            int age = DateTime.Today.Year - dob.Year;
            if (dob.Date > DateTime.Today.AddYears(-age)) age--;
            return age;
        }


        private readonly string[] _validatedProperties =
        {
            nameof(FirstName), nameof(LastName), nameof(DateOfBirth),
            nameof(Email), nameof(PhoneNumber), nameof(IdCardNumber),
            nameof(YearsOfExperience),
            nameof(Street), nameof(Number), nameof(City), nameof(Country)
        };

        public bool IsValid
        {
            get
            {
                foreach (var prop in _validatedProperties)
                    if (this[prop] != null) return false;
                return true;
            }
        }

        private void RefreshValidation()
        {
            foreach (var prop in _validatedProperties)
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsValid)));
        }

        public Address ToAddress()
        {
            return new Address(Street, Number, City, Country);
        }

        public Author ToAuthor(int addressId)
        {
            var dob = DateOnly.FromDateTime(DateOfBirth!.Value);
            int g = int.Parse(YearsOfExperience);
            return new Author(Id, FirstName, LastName, dob, Email, PhoneNumber, IdCardNumber, g, addressId);
        }

        public AuthorDTO()
        {
            TranslationSource.Instance.PropertyChanged += (_, __) => RefreshValidation();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsValid)));
        }


        //za edit konstruktor

        public AuthorDTO(Author author)
        {
            TranslationSource.Instance.PropertyChanged += (_, __) => RefreshValidation();

            Id = author.Id;
            FirstName = author.FirstName;
            LastName = author.LastName;

            DateOfBirth = author.DateOfBirth.ToDateTime(TimeOnly.MinValue);

            Email = author.Email;
            PhoneNumber = author.PhoneNumber;
            IdCardNumber = author.IdCardNumber;

            YearsOfExperience = author.YearsOfExperience.ToString();

            if (author.Address != null)
            {
                Street = author.Address.Street;
                Number = author.Address.Number;
                City = author.Address.City;
                Country = author.Address.Country;
            }
        }
    }
}