using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Электронная_система_центра_ремонта_компьютерной_техники.Data;

namespace Электронная_система_центра_ремонта_компьютерной_техники.Mvvm
{
    public class MainViewModel : ViewModelBase 
    {
        private string _currentSection;
        public string FullName { get; }
        public string Role {  get; }
        public ObservableCollection<string> Menu { get; }
        public string CurrentSection
        {
            get => _currentSection;
            private set => SetProperty(ref _currentSection, value);
        }
        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }
        public event Action? LogoutRequested;

        public MainViewModel(string fullName,string role)
        {
            FullName = fullName;
            Role = role;
            Menu = MenuItemsFor(role);
            _currentSection = Menu.Count > 0 ? Menu[0] : "Главная";

            NavigateCommand = new RelayCommand(p => CurrentSection = p as string ?? "");
            LogoutCommand = new RelayCommand(_ => LogoutRequested?.Invoke());


        }
        private static ObservableCollection<string> MenuItemsFor(string role) => role switch
        {
            Roles.Manager => new() { "Все заявки", "Личный кабинет" },
            Roles.Master => new() { "Мои задания", "Личный кабинет" },
            _ => new() { "Мои заявки", "Новая заявка", "Выполненные заявки", "Личный кабинет" }
        };

    }
}
