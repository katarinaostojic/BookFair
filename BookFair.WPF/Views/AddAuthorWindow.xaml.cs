using BookFair.WPF.DTO;
using BookFair.Core.Models;
using BookFair.Core.DAO;
using System.Windows;

namespace BookFair.WPF.views
{
    public partial class AddAuthorWindow : Window
    {
        public AuthorDTO Author { get; set; }

        private readonly AuthorDAO authorDAO;
        private readonly AddressDAO addressDAO;

        public AddAuthorWindow(AuthorDAO authorDAO, AddressDAO addressDAO)
        {
            InitializeComponent();
            DataContext = this;

            Author = new AuthorDTO();

            this.authorDAO = authorDAO;
            this.addressDAO = addressDAO;

            //DatumRodjenjaInput.DisplayDateEnd = DateTime.Now;
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (Author.IsValid)
            {
                Address a = Author.ToAddress();
                a = addressDAO.AddAddress(a);

                authorDAO.AddAuthor(Author.ToAuthor(a.Id));

                Close();
            }
            else
            {
                MessageBox.Show("Autor ne moze biti dodat. Nisu sva polja validno popunjena.");
            }
        }

        private void OdustaniButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
