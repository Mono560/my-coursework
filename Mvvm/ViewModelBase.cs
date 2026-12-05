using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Электронная_система_центра_ремонта_компьютерной_техники.Mvvm
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        protected bool SetProperty<T>(ref T field, T values, [CallerMemberName] string? name = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, values))
                return false;
            field = values;
            OnPropertyChanged(name);
            return true;
        }
    }
}
