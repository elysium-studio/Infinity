using Microsoft.UI.Xaml.Controls;

namespace Infinity.Shell.WinUI;

public sealed partial class ShowInSystemTrayView :
    UserControl
{
    public ShowInSystemTrayView() => InitializeComponent();

    public ShowInSystemTrayViewModel ViewModel => (ShowInSystemTrayViewModel)DataContext;
}
