using System.Windows;
using Электронная_система_центра_ремонта_компьютерной_техники.Mvvm;

namespace Электронная_система_центра_ремонта_компьютерной_техники
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow() : this("Пользователь", "Клиент") { }
        public MainWindow(string fullName,string role)
        {
            InitializeComponent();
            
            var vm = new MainViewModel(fullName, role);
            DataContext = vm;

            vm.LogoutRequested += () =>
            {
                new Entrance().Show();
                Close();
            };
        }
        
    }
}
