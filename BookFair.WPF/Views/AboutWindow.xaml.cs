using System.Reflection;
using System.Windows;

namespace BookFair.WPF.Views
{
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();

            var v = Assembly.GetExecutingAssembly().GetName().Version;
            VersionText.Text = v != null ? v.ToString() : "1.0.0";
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}