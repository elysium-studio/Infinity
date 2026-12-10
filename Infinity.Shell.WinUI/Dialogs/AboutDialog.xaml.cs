using Infinity.Application.Abstractions;
using Microsoft.UI.Xaml.Controls;

namespace Infinity.Shell.WinUI;

public sealed partial class AboutDialog :
    ContentDialog
{
    public AboutDialog(ITextLocalizer localizer)
    {
        InitializeComponent();

        Title = localizer.GetText("AboutDialogTitle");
        CloseButtonText = localizer.GetText("AboutDialogCloseButton");
    }
}
