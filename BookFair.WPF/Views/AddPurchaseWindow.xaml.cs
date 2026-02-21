using System;
using System.Windows;
using System.Windows.Controls;

namespace BookFair.WPF.Views
{
    public partial class AddPurchaseWindow : Window
    {
        public string ISBN { get; set; }
        public string Title { get; set; }

        public DateTime? PurchaseDate { get; set; }
        public int? Rating { get; set; }   // obavezno polje

        public AddPurchaseWindow(string isbn, string title)
        {
            InitializeComponent();

            ISBN = isbn;
            Title = title;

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
            // Ocena dolazi iz ComboBox-a kao ComboBoxItem (jer nismo pravili ItemsSource listu)
            // pa je najlakše da je pročitaš direktno iz UI-a:
            if (FindName("") is not null)
            {
                // nothing - placeholder (ne koristimo)
            }

            // Nadji ComboBox u vizuelnom stablu (jednostavno: pošto je jedini ComboBox na prozoru)
            ComboBox cb = null;
            foreach (var child in LogicalTreeHelper.GetChildren(this))
            {
                // Grid je root content, pa idemo u njega
                if (child is Grid g)
                {
                    foreach (var c in LogicalTreeHelper.GetChildren(g))
                    {
                        if (c is ComboBox combo)
                        {
                            cb = combo;
                            break;
                        }
                    }
                }
                if (cb != null) break;
            }

            if (PurchaseDate == null)
            {
                MessageBox.Show("Unesite datum kupovine.");
                return;
            }

            if (cb?.SelectedItem is ComboBoxItem item && int.TryParse(item.Content?.ToString(), out int parsed))
            {
                Rating = parsed;
            }
            else
            {
                MessageBox.Show("Izaberite ocenu (1-5).");
                return;
            }

            DialogResult = true;
            Close();
        }
    }
}