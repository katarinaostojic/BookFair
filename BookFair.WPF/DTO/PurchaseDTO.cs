using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BookFair.WPF.DTO
{
    public class PurchaseDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public string ISBN { get; }
        public string Naziv { get; }

        private string _ocena = string.Empty;
        public string Ocena
        {
            get => _ocena;
            set { if (value != _ocena) { _ocena = value; OnPropertyChanged(); } }
        }

        private DateTime? _datumKupovine;
        public DateTime? DatumKupovine
        {
            get => _datumKupovine;
            set { if (value != _datumKupovine) { _datumKupovine = value; OnPropertyChanged(); } }
        }

        public PurchaseDTO(string isbn, string naziv)
        {
            ISBN = isbn;
            Naziv = naziv;
        }

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(Ocena))
                {
                    if (string.IsNullOrWhiteSpace(Ocena)) return "Ocena je obavezna.";
                    if (!int.TryParse(Ocena, out var r)) return "Ocena mora biti ceo broj.";
                    if (r < 1 || r > 5) return "Ocena mora biti u opsegu 1-5.";
                }

                if (columnName == nameof(DatumKupovine))
                {
                    if (DatumKupovine == null) return "Datum kupovine je obavezan.";
                }

                return null;
            }
        }

        private readonly string[] _validatedProperties = { nameof(Ocena), nameof(DatumKupovine) };
        public bool IsValid => _validatedProperties.All(p => this[p] == null);

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsValid)));
        }
    }
}