using System;
using System.Linq;
using System.Windows;
using BookFair.WPF.DTO;
using BookFair.Core.Controllers;
using BookFair.WPF.Localization;

namespace BookFair.WPF.Views
{
    public partial class AddVisitorWindow : Window
    {
        public VisitorDTO Visitor { get; set; }

        private readonly VisitorController _visitorController;
        private string T(string key) => TranslationSource.Instance[key];
        private string L(string msgOrKey)
        {
            var t = T(msgOrKey);
            return t == $"!{msgOrKey}!" ? msgOrKey : t;
        }

        public AddVisitorWindow(VisitorController visitorController)
        {
            InitializeComponent();

            _visitorController = visitorController;

            Visitor = new VisitorDTO();
            Visitor.MembershipCardExists = (id, ck) =>
                _visitorController.GetAllVisitors().Any(v =>
                    v.Id != id &&
                    string.Equals((v.MembershipNumberCard ?? "").Trim(), (ck ?? "").Trim(), StringComparison.OrdinalIgnoreCase));

            DataContext = this;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (!Visitor.IsValid)
            {
                MessageBox.Show(T("Msg_AddVisitor_Invalid"));
                return;
            }

            try
            {
                var address = Visitor.ToAddress();
                var visitor = Visitor.ToVisitor(addressId: 0);
                _visitorController.AddVisitor(visitor, address);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(T("Msg_Error_Format"), L(ex.Message)));
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}