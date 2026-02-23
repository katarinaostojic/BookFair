using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookFair.WPF.Views
{
    public partial class PublishersWindow : Window, IObserver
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

            // da bi se publisherwindow automatski rifresovao
            _bookController.Subscribe(this);
            Closed += (_, __) => _bookController.Unsubscribe(this);
        }
        public void Update()
        {
            PublishersGrid.Items.Refresh();
        }

        private void OpenPublisherBooks_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPublisher == null)
            {
                MessageBox.Show(Properties.Resources.Msg_SelectPublisher);
                return;
            }

            var win = new PublisherBooksWindow(_bookController, SelectedPublisher) { Owner = this };
            win.ShowDialog();
        }

        private void OpenPublisherAuthors_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPublisher == null)
            {
                MessageBox.Show(Properties.Resources.Msg_SelectPublisher);
                return;
            }

            var win = new PublisherAuthorsWindow(_bookController, SelectedPublisher) { Owner = this };
            win.ShowDialog();

            PublishersGrid.Items.Refresh();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}