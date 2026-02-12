using System.Windows;
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.WPF.DTO;

namespace BookFair.WPF.Views
{
    public partial class EditVisitorWindow : Window
    {
        public VisitorDTO Visitor { get; set; }

        private readonly VisitorDAO visitorDAO;
        private readonly AddressDAO addressDAO;

        // Pamtimo ID-jeve kao i ona, jer oni ne smeju da se menjaju u formi
        private readonly int _visitorId;
        private readonly int _addressId;

        public EditVisitorWindow(VisitorDAO visitorDAO, AddressDAO addressDAO, Visitor selectedVisitor)
        {
            InitializeComponent();
            DataContext = this;

            this.visitorDAO = visitorDAO;
            this.addressDAO = addressDAO;

            // Pamtimo originalne ID-jeve iz selektovanog modela
            _visitorId = selectedVisitor.Id;
            _addressId = selectedVisitor.AddressId;

            // Popunjavamo DTO koristeći konstruktor za edit
            Visitor = new VisitorDTO(selectedVisitor);

            /*if (DatumRodjenjaInput != null)
            {
                DatumRodjenjaInput.DisplayDateEnd = DateTime.Now;
            }*/
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Visitor.IsValid)
            {
                MessageBox.Show("Posetilac ne može biti izmenjen. Nisu sva polja validno popunjena.");
                return;
            }

            // 1) Izmeni adresu (mora ostati isti ID adrese)
            Address updatedAddress = Visitor.ToAddress();
            updatedAddress.Id = _addressId;

            addressDAO.UpdateAddress(updatedAddress);

            // 2) Izmeni posetioca (isti ID posetioca, ista adresa)
            // Koristimo ToVisitor metodu kojoj prosleđujemo zapamćeni ID adrese
            Visitor updatedVisitor = Visitor.ToVisitor(_addressId);
            updatedVisitor.Id = _visitorId;

            visitorDAO.EditVisitor(updatedVisitor);

            Close();
        }

        private void OdustaniButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
