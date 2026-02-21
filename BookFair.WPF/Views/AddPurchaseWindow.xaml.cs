using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookFair.WPF.Views
{
    public partial class AddPurchaseWindow : Window
    {
        public string ISBN { get; }
        public string Naziv { get; }

        public ObservableCollection<int> Ratings { get; } = new ObservableCollection<int> { 1, 2, 3, 4, 5 };

        public int? Rating { get; set; }
        public DateTime? PurchaseDate { get; set; }

        public AddPurchaseWindow(string isbn, string naziv)
        {
            InitializeComponent();

            ISBN = isbn;
            Naziv = naziv;

            PurchaseDate = DateTime.Today;

            DataContext = this;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (Rating == null)
            {
                MessageBox.Show("Izaberite ocenu (1-5).");
                return;
            }

            if (PurchaseDate == null)
            {
                MessageBox.Show("Unesite datum kupovine.");
                return;
            }

            DialogResult = true;
            Close();
        }
    }
}