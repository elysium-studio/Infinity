using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Elysium.Application.Abstractions;
using Elysium.Presentation;

namespace Infinity.Shell;

public sealed partial class DesktopSnapLayoutOptionViewModel :
    ObservableCollectionViewModel<DesktopSnapLayoutSlotViewModel>
{
    private const double SlotSpacing = 4;

    [ObservableProperty]
    private bool isSelected;

    public DesktopSnapLayoutOptionViewModel(IServiceProvider provider,
        IServiceFactory factory,
        IMessenger messenger,
        IDisposer disposer,
        DesktopSnapLayoutDefinition definition,
        double previewWidth,
        double previewHeight) : base(provider, factory, messenger, disposer)
    {
        Kind = definition.Kind;
        PreviewWidth = previewWidth;
        PreviewHeight = previewHeight;
        AddRange(definition.Slots.Select(slot => CreateSlot(slot, previewWidth, previewHeight)));
    }

    public DesktopSnapLayoutKind Kind { get; }

    public string Name => Kind.ToString();

    public double PreviewWidth { get; }

    public double PreviewHeight { get; }

    public void SetInteractionState(DesktopSnapLayoutOptionInteractionState state)
    {
        foreach (DesktopSnapLayoutSlotViewModel slot in this)
        {
            slot.SetInteractionState(state);
        }
    }

    private DesktopSnapLayoutSlotViewModel CreateSlot(DesktopSnapSlot slot, double previewWidth, double previewHeight)
    {
        double halfSpacing = SlotSpacing / 2;
        double left = (slot.X * previewWidth) + (slot.X > 0 ? halfSpacing : 0);
        double top = (slot.Y * previewHeight) + (slot.Y > 0 ? halfSpacing : 0);
        double right = ((slot.X + slot.Width) * previewWidth) - (slot.X + slot.Width < 1 ? halfSpacing : 0);
        double bottom = ((slot.Y + slot.Height) * previewHeight) - (slot.Y + slot.Height < 1 ? halfSpacing : 0);
        return new(Provider!, Factory!, Messenger, Disposer!, left, top, Math.Max(0, right - left), Math.Max(0, bottom - top));
    }
}
