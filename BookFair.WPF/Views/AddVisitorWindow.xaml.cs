using System.Windows;
using BookFair.WPF.DTO;
using BookFair.Core.Models;
using BookFair.Core.DAO;

namespace BookFair.WPF.Views
{
    /// <summary>
    /// Interaction logic for AddVisitorWindow.xaml
    /// </summary>
    public partial class AddVisitorWindow : Window
    {
        public VisitorDTO Visitor { get; set; }

        private readonly VisitorDAO visitorDAO;
        private readonly AddressDAO addressDAO;

        // Prosleđujemo DAO-ve kroz konstruktor
        public AddVisitorWindow(VisitorDAO visitorDAO, AddressDAO addressDAO)
        {
            InitializeComponent();
            DataContext = this;

            Visitor = new VisitorDTO();

            this.visitorDAO = visitorDAO;
            this.addressDAO = addressDAO;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (Visitor.IsValid)
            {
                // Prvo čuvamo adresu u bazu (fajl)
                Address a = Visitor.ToAddress();
                a = addressDAO.AddAddress(a);

                // Onda čuvamo posetioca koristeći ID te nove adrese
                visitorDAO.AddVisitor(Visitor.ToVisitor(a.Id));

                Close();
            }
            else
            {
                MessageBox.Show("Posetilac ne može biti dodat. Nisu sva polja validno popunjena.");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
