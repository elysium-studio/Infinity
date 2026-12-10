using Microsoft.UI.Xaml.Controls;

namespace Infinity.Shell.WinUI;

public sealed partial class AboutView :
    UserControl
{
    public AboutView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => Bindings.Update();
    }

    public AboutViewModel? ViewModel => DataContext as AboutViewModel;
}
