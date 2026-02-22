using BookFair.Core.Controllers;
using BookFair.Core.Models;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookFair.WPF.Views
{
    public partial class PublishersWindow : Window
    {
        private readonly BookController _bookController;

        public ObservableCollection<Publisher> Publishers { get; set; } = new();
        public Publisher SelectedPublisher { get; set; }

        public PublishersWindow(BookController bookController)
        {
            InitializeComponent();
            _bookController = bookController;

            foreach (var p in _bookController.GetAllPublishers())
                Publishers.Add(p);

            DataContext = this;
        }

        private void OpenPublisherBooks_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPublisher == null)
            {
                MessageBox.Show("Morate selektovati izdavača.");
                return;
            }

            var win = new PublisherBooksWindow(_bookController, SelectedPublisher) { Owner = this };
            win.ShowDialog();
        }

        private void OpenPublisherAuthors_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPublisher == null)
            {
                MessageBox.Show("Morate selektovati izdavača.");
                return;
            }

            var win = new PublisherAuthorsWindow(_bookController, SelectedPublisher) { Owner = this };
            win.ShowDialog();

            PublishersGrid.Items.Refresh();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}