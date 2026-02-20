using System;
using System.Windows;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WPF.DTO;

namespace BookFair.WPF.Views
{
    public partial class EditAuthorWindow : Window
    {
        public AuthorDTO Author { get; set; }

        private readonly AuthorController _authorController;
        private readonly int _authorId;
        private readonly int _addressId;

        public EditAuthorWindow(AuthorController authorController, Author selectedAuthor)
        {
            InitializeComponent();
            DataContext = this;

            _authorController = authorController;

            _authorId = selectedAuthor.Id;
            _addressId = selectedAuthor.AddressId;

            Author = new AuthorDTO(selectedAuthor);
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Author.IsValid)
            {
                MessageBox.Show("Autor ne moze biti izmenjen. Nisu sva polja validno popunjena.");
                return;
            }

            try
            {
                var updatedAddress = Author.ToAddress();
                updatedAddress.Id = _addressId;

                var updatedAuthor = Author.ToAuthor(_addressId);
                updatedAuthor.Id = _authorId;
                updatedAuthor.AddressId = _addressId;

                _authorController.UpdateAuthor(updatedAuthor, updatedAddress);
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
