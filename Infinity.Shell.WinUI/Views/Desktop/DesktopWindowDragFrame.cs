using Windows.Foundation;

namespace Infinity.Shell.WinUI;

internal readonly record struct DesktopWindowDragFrame(int ScreenX,
    int ScreenY,
    Point Position,
    bool IsButtonDown);
