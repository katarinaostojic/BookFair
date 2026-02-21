using System.Windows;

namespace BookFair.WPF.Views
{
    public partial class ConfirmRemoveWishlistWindow : Window
    {
        public ConfirmRemoveWishlistWindow()
        {
            InitializeComponent();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }
}