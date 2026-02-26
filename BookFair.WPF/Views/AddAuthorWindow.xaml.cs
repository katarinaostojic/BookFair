using System;
using System.Linq;
using System.Windows;
using BookFair.WPF.DTO;
using BookFair.Core.Controllers;
using BookFair.WPF.Localization;

namespace BookFair.WPF.Views
{
    public partial class AddAuthorWindow : Window
    {
        public AuthorDTO Author { get; set; }
        private readonly AuthorController _authorController;

        private string T(string key) => TranslationSource.Instance[key];
        private string L(string msgOrKey)
        {
            var t = T(msgOrKey);
            return t == $"!{msgOrKey}!" ? msgOrKey : t;
        }

        public AddAuthorWindow(AuthorController authorController)
        {
            InitializeComponent();

            _authorController = authorController;

            Author = new AuthorDTO();
            Author.IdCardExists = (id, lk) =>
                _authorController.GetAllAuthors().Any(a =>
                    a.Id != id &&
                    string.Equals((a.IdCardNumber ?? "").Trim(), (lk ?? "").Trim(), StringComparison.OrdinalIgnoreCase));

            DataContext = this;
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Author.IsValid)
            {
                MessageBox.Show(T("AddAuthor_Msg_Invalid"));
                return;
            }

            try
            {
                var address = Author.ToAddress();
                var author = Author.ToAuthor(addressId: 0);

                _authorController.AddAuthor(author, address);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(T("Msg_Error_Format"), L(ex.Message)));
            }
        }

        private void OdustaniButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}