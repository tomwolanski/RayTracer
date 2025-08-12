using System;
using System.Linq;
using Avalonia;
using Avalonia.Logging.Serilog;
using Painter.Gui.ViewModels;

namespace Painter.Gui
{
    class Program
    {
        static void Main(string[] args)
        {
            var sceneName = args.First();

            BuildAvaloniaApp().Start<MainWindow>(() => new MainWindowViewModel(sceneName));
        }

        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .LogToDebug();
    }
}
