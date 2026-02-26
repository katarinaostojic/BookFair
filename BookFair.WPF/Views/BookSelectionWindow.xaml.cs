using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using BookFair.WPF.DTO;
using BookFair.WPF.Localization;
using System.Globalization;

namespace BookFair.WPF.Views
{
    public partial class BookSelectionWindow : Window
    {
        public ObservableCollection<BookSelectDTO> BookOptions { get; set; }

        private string T(string key) => TranslationSource.Instance[key];
        private CultureInfo C => TranslationSource.Instance.CurrentCulture;

        // Property za "Selektuj sve" checkbox u zaglavlju
        private bool _selectAllBooks;
        public bool SelectAllBooks
        {
            get => _selectAllBooks;
            set
            {
                _selectAllBooks = value;
                foreach (var bookOption in BookOptions)
                {
                    bookOption.IsSelected = value;
                }
            }
        }

        public BookSelectionWindow(List<BookSelectDTO> booksToDisplay)
        {
            InitializeComponent();
            DataContext = this;
            BookOptions = new ObservableCollection<BookSelectDTO>(booksToDisplay);
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            // Provera da li je barem jedna knjiga selektovana
            if (!BookOptions.Any(b => b.IsSelected))
            {
                MessageBox.Show(T("Msg_SelectAtLeastOneBook"), T("Msg_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            DialogResult = true;
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}