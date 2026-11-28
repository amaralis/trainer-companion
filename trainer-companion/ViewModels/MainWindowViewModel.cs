using System;
using System.Collections.Generic;
using System.Text;
using trainer_companion.MVVM;
using trainer_companion.Navigation;

namespace trainer_companion.ViewModels
{
    class MainWindowViewModel : ObservableObjectBase
    {
        public Navigator Navigator { get; }
        public MainWindowViewModel(Navigator navigator)
        {
            this.Navigator = navigator;
        }

    }
}
