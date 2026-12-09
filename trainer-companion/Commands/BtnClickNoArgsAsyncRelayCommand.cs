using System.Windows.Input;

namespace trainer_companion.Commands
{
    internal class BtnClickNoArgsAsyncRelayCommand<T> : ICommand
    {
        public readonly Action<T> execute;

        public BtnClickNoArgsAsyncRelayCommand(Action<T> execute)
        {
            this.execute = execute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            // For simplicity, we can always return true here. You can add logic to enable/disable the button based on certain conditions.
            return true;
        }

        public void Execute(object? parameter)
        {
            execute((T)parameter!);
        }
    }
}
