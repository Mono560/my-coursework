using System.Windows;
using Microsoft.Data.Sqlite;
using Электронная_система_центра_ремонта_компьютерной_техники.ViewModel;

namespace Электронная_система_центра_ремонта_компьютерной_техники
{

    public partial class Registr : Window
    {
        private readonly RegisterViewModel _vm = new();
        public Registr()
        {
            InitializeComponent();
            DataContext = _vm;
            _vm.CloseRequested += ok => DialogResult = ok;

        }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
            => _vm.Password = PasswordBox.Password;
        private void ConfirmBox_PasswordChanged(object sender, RoutedEventArgs e)
            => _vm.ConfirmPassword = ConfirmBox.Password;

    }
}
