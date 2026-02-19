using System;
using System.Windows;
using BookFair.WPF.DTO;
using BookFair.Core.Controllers;

namespace BookFair.WPF.Views
{
    /// <summary>
    /// Interaction logic for AddVisitorWindow.xaml
    /// </summary>
    public partial class AddVisitorWindow : Window
    {
        public VisitorDTO Visitor { get; set; }

        private readonly VisitorController _visitorController;

        public AddVisitorWindow(VisitorController visitorController)
        {
            InitializeComponent();
            DataContext = this;

            Visitor = new VisitorDTO();
            _visitorController = visitorController;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (!Visitor.IsValid)
            {
                MessageBox.Show("Posetilac ne moze biti dodat. Nisu sva polja validno popunjena.");
                return;
            }

            try
            {
                var address = Visitor.ToAddress();
                var visitor = Visitor.ToVisitor(addressId: 0); // controller ce postaviti pravi AddressId
                _visitorController.AddVisitor(visitor, address);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
