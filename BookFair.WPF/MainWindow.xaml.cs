using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace BookFair.WPF
{
    //partial znaci da mi je podeljeno na dva dela xaml i xaml.cs
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer();

        public MainWindow()
        {
            //ucita mi xaml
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
        }

        // centriranje + “radi na svakom monitoru”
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
            //kad predjem na sledeci tab kazem wpf da se to desilo
            UpdateStatusForCurrentTab();
        }

        private void UpdateStatusForCurrentTab()
        {
            if (MainTabs?.SelectedItem is TabItem tab)
                StatusLeftText.Text = $"Sajam knjiga - {tab.Header}";
        }
        private void AddButton_Click(object sender, RoutedEventArgs e) { }
        private void EditButton_Click(object sender, RoutedEventArgs e) { }
        private void DeleteButton_Click(object sender, RoutedEventArgs e) { }
        private void SearchButton_Click(object sender, RoutedEventArgs e) { }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }
}
