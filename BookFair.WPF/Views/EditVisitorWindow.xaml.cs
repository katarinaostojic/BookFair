using System;
using System.Windows;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WPF.DTO;

namespace BookFair.WPF.Views
{
    public partial class EditVisitorWindow : Window
    {
        public VisitorDTO Visitor { get; set; }

        private readonly VisitorController _visitorController;

        private readonly int _visitorId;
        private readonly int _addressId;

        public EditVisitorWindow(VisitorController visitorController, Visitor selectedVisitor)
        {
            InitializeComponent();
            DataContext = this;

            _visitorController = visitorController;

            _visitorId = selectedVisitor.Id;
            _addressId = selectedVisitor.AddressId;

            Visitor = new VisitorDTO(selectedVisitor);
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Visitor.IsValid)
            {
                MessageBox.Show("Posetilac ne može biti izmenjen. Nisu sva polja validno popunjena.");
                return;
            }

            try
            {
                var updatedAddress = Visitor.ToAddress();
                updatedAddress.Id = _addressId;

                var updatedVisitor = Visitor.ToVisitor(_addressId);
                updatedVisitor.Id = _visitorId;
                updatedVisitor.AddressId = _addressId;

                _visitorController.UpdateVisitor(updatedVisitor, updatedAddress);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void OdustaniButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
