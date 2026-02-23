using BookFair.WPF.Localization;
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
            string versionString = v != null ? v.ToString() : "1.0.0";
            VersionLabel.Text = string.Format(TranslationSource.Instance["About_Version_Format"], versionString);
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}