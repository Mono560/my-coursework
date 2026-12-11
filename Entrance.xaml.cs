using System.Windows;
using Электронная_система_центра_ремонта_компьютерной_техники.ViewModel;

namespace Электронная_система_центра_ремонта_компьютерной_техники
{
    public partial class Entrance : Window
    {
        private readonly EntranceViewModel _vm = new();
        public Entrance()
        
        {
            InitializeComponent();
            DataContext = _vm;

            _vm.RegisterRequested += OpenRegister;
            _vm.LoginSucceeded += OpenMain;
        }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
            => _vm.Password = PasswordBox.Password;
        private void OpenRegister()
        {
            Hide();

            var register = new Registr
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            var ok = register.ShowDialog();

            Show();
            Activate();
            if(ok == true)
            {
                MessageBox.Show("Учётная запись создана.Теперь можно войти.",
                "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                _vm.Login = "";
                _vm.Password = "";
                PasswordBox.Clear();
                LoginBox.Focus();
            }
        }
        private void OpenMain(string fullName, string role)
        {
            var main = new MainWindow(fullName, role);
            main.Show();
            Close();
        }
    }       
}        
