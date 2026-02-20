using System.Windows;
using BookFair.WPF.DTO;
using BookFair.Core.Controllers;

namespace BookFair.WPF.Views
{
    public partial class AddAuthorWindow : Window
    {
        public AuthorDTO Author { get; set; }
        private readonly AuthorController _authorController;

        public AddAuthorWindow(AuthorController authorController)
        {
            InitializeComponent();
            DataContext = this;

            _authorController = authorController;
            Author = new AuthorDTO();
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Author.IsValid)
            {
                MessageBox.Show("Autor ne moze biti dodat. Nisu sva polja validno popunjena.");
                return;
            }

            var address = Author.ToAddress();
            var author = Author.ToAuthor(addressId: 0);

            _authorController.AddAuthor(author, address);
            Close();
        }

        private void OdustaniButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
