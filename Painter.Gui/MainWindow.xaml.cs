using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Painter.Gui.ViewModels;

namespace Painter.Gui
{
    public class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            //DataContext = new MainWindowViewModel();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}