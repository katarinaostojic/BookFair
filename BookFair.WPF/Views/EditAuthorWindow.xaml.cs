using System.Windows;
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.WPF.DTO;

namespace BookFair.WPF.views
{
    public partial class EditAuthorWindow : Window
    {
        public AuthorDTO Author { get; set; }

        private readonly AuthorDAO authorDAO;
        private readonly AddressDAO addressDAO;

        private readonly int _authorId;
        private readonly int _addressId;

        public EditAuthorWindow(AuthorDAO authorDAO, AddressDAO addressDAO, Author selectedAuthor)
        {
            InitializeComponent();
            DataContext = this;

            this.authorDAO = authorDAO;
            this.addressDAO = addressDAO;

            // pamtimo ID-jeve (NE SMEJU da se menjaju kroz formu)
            _authorId = selectedAuthor.Id;
            _addressId = selectedAuthor.AddressId;

            // popuni DTO iz selektovanog autora (i adrese)
            Author = new AuthorDTO(selectedAuthor);

            // ako se u DTO ne mapira AddressId, ovde je najmanje bitno jer mi pamtimo _addressId
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Author.IsValid)
            {
                MessageBox.Show("Autor ne moze biti izmenjen. Nisu sva polja validno popunjena.");
                return;
            }

            // 1) izmeni adresu (isti ID)
            Address updatedAddress = Author.ToAddress();
            updatedAddress.Id = _addressId;                 // bitno: ostaje ista adresa

            addressDAO.UpdateAddress(updatedAddress);

            // 2) izmeni autora (isti ID, isti AddressId)
            Author updatedAuthor = Author.ToAuthor(_addressId);
            updatedAuthor.Id = _authorId;

            authorDAO.UpdateAuthor(updatedAuthor);

            Close();
        }

        private void OdustaniButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
