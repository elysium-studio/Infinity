namespace Infinity.Shell;

public sealed class DesktopContentDragNavigation
{
    private bool modifiersHeld;

    public DesktopContentDragTarget Update(bool held, DesktopContentDragTarget target)
    {
        bool released = modifiersHeld && !held;
        modifiersHeld = held;
        return released && target.Page >= 0 ? target : DesktopContentDragTarget.None;
    }

    public void Reset() => modifiersHeld = false;
}
