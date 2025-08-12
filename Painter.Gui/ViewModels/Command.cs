using System;
using System.Threading;
using System.Windows.Input;

namespace Painter.Gui.ViewModels
{
    public class Command : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        private readonly SynchronizationContext _ctx = SynchronizationContext.Current;

        private Command(Action execute)
        : this(execute, () => true)
        { }

        private Command(Action execute, Func<bool> canExecute)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute();
        public void Execute(object parameter) => _execute();

        public void RaiseCanExecute() => _ctx.Post(_ => CanExecuteChanged?.Invoke(this, EventArgs.Empty), this);
        
        public event EventHandler CanExecuteChanged;

        public static Command Create(Action execute)
        {
            return new Command(execute);
        }
        
        public static Command Create(Action execute, Func<bool> canExecute)
        {
            return new Command(execute, canExecute);
        }
    }
}