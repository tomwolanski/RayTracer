using Avalonia;
using Avalonia.Markup.Xaml;

namespace Painter.Gui
{
    public class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }
   }
}