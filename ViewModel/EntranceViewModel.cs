using System;
using System.Configuration;
using System.Windows.Input;
using Электронная_система_центра_ремонта_компьютерной_техники.Data;
using Электронная_система_центра_ремонта_компьютерной_техники.Mvvm;

namespace Электронная_система_центра_ремонта_компьютерной_техники.ViewModel
{
    public class EntranceViewModel : ViewModelBase
    {
        private string _login = "";
        private string _password = "";
        private string _error = "";

        public string Login { get => _login; set => SetProperty(ref _login, value); }
        public string Password { get => _login; set => SetProperty(ref _password, value); }
        public string Error { get => _error; set => SetProperty(ref _error, value); }


        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        public event Action<string>? LoginSucceeded;
        public event Action? RegisterRequested;

        public EntranceViewModel()
        {
            LoginCommand = new RelayCommand(_ => Dologin());
            RegisterCommand = new RelayCommand(_ => RegisterRequested?.Invoke());
        }
        private void Dologin()
        {
            Error = "";
            var login = Login.Trim();

            if (login.Length == 0 || Password.Length == 0)
            {
                Error = "Введите логин и пароль.";
                return;
            }
            if (!Users.CheckPassword(login, Password))
            {
                Error = "Неверный логин или пароль.";
                Password = "";
                return;
            }
            LoginSucceeded?.Invoke(Users.GetFullName(login) ?? login);
        }
    }
}
