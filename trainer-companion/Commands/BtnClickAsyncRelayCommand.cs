using System.Windows.Input;

namespace trainer_companion.Commands
{
    internal class BtnClickAsyncRelayCommand : ICommand
    {
        private readonly Func<Task> execute;

        public BtnClickAsyncRelayCommand(Func<Task> execute)
        {
            this.execute = execute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            // For simplicity, we can always return true here. You can add logic to enable/disable the button based on certain conditions.
            return true;
        }

        public void Execute(object parameter)
        {
            execute();
        }
    }
}
