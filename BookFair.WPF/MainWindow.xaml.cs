using BookFair.Core.Models;
using BookFair.WPF.Controllers;
using BookFair.WPF.views;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace BookFair.WPF
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        public AppData AppData { get; private set; }

        public MainWindow()
        {
            InitializeComponent();

            // sat u status baru
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (_, __) =>
            {
                DisplayDateTextBlock.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
            };
            _timer.Start();

            // inicijalno upiši koji je tab aktivan
            UpdateStatusForCurrentTab();

            // updatuj kad se prebaci tab file open opciju
            UpdateOpenMenuState();

            AppData = new AppData();

            // popuni tabelu autora
            RefreshAuthorsTable();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var work = SystemParameters.WorkArea;

            double targetW = work.Width * 0.75;
            double targetH = work.Height * 0.75;

            Width = targetW;
            Height = targetH;

            Left = work.Left + (work.Width - Width) / 2;
            Top = work.Top + (work.Height - Height) / 2;
        }

        private void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateStatusForCurrentTab();
            UpdateOpenMenuState();
        }

        private void UpdateStatusForCurrentTab()
        {
            if (MainTabs?.SelectedItem is TabItem tab)
                StatusLeftText.Text = $"Sajam knjiga - {tab.Header}";
        }

        private void UpdateOpenMenuState()
        {
            // reset
            OpenPosetioci.IsChecked = false;
            OpenKnjige.IsChecked = false;
            OpenAutori.IsChecked = false;
            OpenIzdavaci.IsChecked = false;

            if (MainTabs?.SelectedItem is not TabItem tab) return;

            var header = tab.Header?.ToString();

            if (header == "Posetioci") OpenPosetioci.IsChecked = true;
            else if (header == "Knjige") OpenKnjige.IsChecked = true;
            else if (header == "Autori") OpenAutori.IsChecked = true;
            else if (header == "Izdavači") OpenIzdavaci.IsChecked = true;
        }
        private void RefreshAuthorsTable()
        {
            // učitavam iz csv-a
            var authors = AppData.LoadAuthors();

            AuthorsGrid.ItemsSource = authors;
            AuthorsGrid.Items.Refresh();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabs?.SelectedItem is not TabItem tab) return;

            if (tab.Header?.ToString() == "Autori")
            {
                var win = new AddAuthorWindow(AppData.AuthorDAO, AppData.AddressDAO);
                win.Owner = this;     
                win.ShowDialog();     

                // posle zatvaranja: ponovo učitaj iz fajla
                RefreshAuthorsTable();
                return;
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabs?.SelectedItem is not TabItem tab) return;

            if (tab.Header?.ToString() != "Autori")
                return;

            if (AuthorsGrid.SelectedItem is not Author selectedAuthor)
            {
                MessageBox.Show("Morate selektovati autora za izmenu.");
                return;
            }

            var win = new EditAuthorWindow(AppData.AuthorDAO, AppData.AddressDAO, selectedAuthor);
            win.Owner = this;
            win.ShowDialog();

            RefreshAuthorsTable();
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e) { }
        private void SearchButton_Click(object sender, RoutedEventArgs e) { }
        private void OpenPosetioci_Click(object sender, RoutedEventArgs e) => MainTabs.SelectedIndex = 0;
        private void OpenAutori_Click(object sender, RoutedEventArgs e) => MainTabs.SelectedIndex = 1;
        private void OpenKnjige_Click(object sender, RoutedEventArgs e) => MainTabs.SelectedIndex = 2;
        //private void OpenIzdavaci_Click(object sender, RoutedEventArgs e)
        //{
        //    MessageBox.Show("Tab Izdavači jos nije dodat.");
        //}

        private void OpenIzdavaci_Click(object sender, RoutedEventArgs e)
        {
            // tvoj kod ovde
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
