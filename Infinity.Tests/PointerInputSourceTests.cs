using Elysium.Platform.Abstractions;
using Infinity.Application;
using Infinity.Platform.Windows;

namespace Infinity.Tests;

public sealed partial class PointerInputSourceTests
{
    [Fact]
    public void MovementIsReportedWhenModifiersWereAlreadyHeld()
    {
        TestMouseInputSource mouse = new();
        TestModifierKeyState modifiers = new() { IsActive = true };
        using PointerInputSource pointer = new(mouse, modifiers, new ScrollPresentationSession(), new ScrollInputSuppression());
        (int X, int Y)? position = null;
        pointer.CursorMoved += (x, y) => position = (x, y);
        mouse.RaiseMouseMoved(120, 240);
        Assert.Equal((120, 240), position);
    }

    [Fact]
    public void MovementWithoutModifiersDoesNotTriggerDragDetection()
    {
        TestMouseInputSource mouse = new();
        TestModifierKeyState modifiers = new();
        using PointerInputSource pointer = new(mouse, modifiers, new ScrollPresentationSession(), new ScrollInputSuppression());
        int notifications = 0;
        pointer.CursorMoved += (x, y) => notifications++;
        mouse.RaiseMouseMoved(120, 240);
        Assert.Equal(0, notifications);
        modifiers.IsActive = true;
        mouse.RaiseMouseMoved(130, 250);
        Assert.Equal(1, notifications);
        modifiers.IsActive = false;
        mouse.RaiseMouseMoved(140, 260);
        Assert.Equal(1, notifications);
    }

    [Fact]
    public void KeyboardOnlySuppressionStillRoutesWheelToTheOverview()
    {
        TestMouseInputSource mouse = new();
        ScrollPresentationSession presentation = new();
        ScrollInputSuppression suppression = new();
        using PointerInputSource pointer = new(mouse, new TestModifierKeyState { IsActive = true }, presentation, suppression);
        using IDisposable lease = suppression.SuppressKeyboard();
        int receivedDelta = 0;
        pointer.ScrollDeltaReceived += delta => receivedDelta = delta;
        presentation.Begin();
        Assert.True(mouse.RaiseWheelScrolled(120).Handled);
        Assert.Equal(120, receivedDelta);
    }

    [Fact]
    public void ModifiedMiddleButtonIsHandledBeforeRaisingTrigger()
    {
        TestMouseInputSource mouse = new();
        TestModifierKeyState modifiers = new()
        {
            IsActive = true
        };
        using PointerInputSource pointer = new(mouse, modifiers, new ScrollPresentationSession(), new ScrollInputSuppression());
        int triggers = 0;
        pointer.MiddleButtonClicked += () => triggers++;
        MouseButtonEventArgs args = mouse.RaiseMiddleButtonPressed();
        Assert.True(args.Handled);
        Assert.Equal(1, triggers);
    }

    [Fact]
    public void UnmodifiedMiddleButtonRemainsAvailableToWindows()
    {
        TestMouseInputSource mouse = new();
        TestModifierKeyState modifiers = new();
        using PointerInputSource pointer = new(mouse, modifiers, new ScrollPresentationSession(), new ScrollInputSuppression());
        int triggers = 0;
        pointer.MiddleButtonClicked += () => triggers++;
        MouseButtonEventArgs args = mouse.RaiseMiddleButtonPressed();
        Assert.False(args.Handled);
        Assert.Equal(0, triggers);
    }

    [Fact]
    public void UnmodifiedWheelIsCapturedWhilePresentationIsActive()
    {
        TestMouseInputSource mouse = new();
        TestModifierKeyState modifiers = new();
        ScrollPresentationSession presentation = new();
        using PointerInputSource pointer = new(mouse, modifiers, presentation, new ScrollInputSuppression());
        int receivedDelta = 0;
        pointer.ScrollDeltaReceived += delta => receivedDelta = delta;
        presentation.Begin();
        MouseWheelEventArgs args = mouse.RaiseWheelScrolled(120);
        Assert.True(args.Handled);
        Assert.Equal(120, receivedDelta);
    }

    [Fact]
    public void UnmodifiedWheelRemainsAvailableWhenPresentationIsInactive()
    {
        TestMouseInputSource mouse = new();
        TestModifierKeyState modifiers = new();
        using PointerInputSource pointer = new(mouse, modifiers, new ScrollPresentationSession(), new ScrollInputSuppression());
        int triggers = 0;
        pointer.ScrollDeltaReceived += _ => triggers++;
        MouseWheelEventArgs args = mouse.RaiseWheelScrolled(120);
        Assert.False(args.Handled);
        Assert.Equal(0, triggers);
    }

    [Fact]
    public void SuppressedWheelRemainsAvailableWhilePresentationIsActive()
    {
        TestMouseInputSource mouse = new();
        TestModifierKeyState modifiers = new();
        ScrollPresentationSession presentation = new();
        ScrollInputSuppression suppression = new();
        using PointerInputSource pointer = new(mouse, modifiers, presentation, suppression);
        using IDisposable lease = suppression.Suppress();
        int triggers = 0;
        pointer.ScrollDeltaReceived += _ => triggers++;
        presentation.Begin();
        MouseWheelEventArgs args = mouse.RaiseWheelScrolled(120);
        Assert.False(args.Handled);
        Assert.Equal(0, triggers);
    }

    private sealed partial class TestMouseInputSource :
        IMouseInputSource
    {
        public event Action? MiddleButtonDown;

        public event EventHandler<MouseButtonEventArgs>? MiddleButtonPressed;

        event Action? IMouseInputSource.LeftButtonDown
        {
            add
            {
            }

            remove
            {
            }
        }

        event Action? IMouseInputSource.RightButtonDown
        {
            add
            {
            }

            remove
            {
            }
        }

        public event EventHandler<MouseMoveEventArgs>? MouseMoved;

        public void RaiseMouseMoved(int x, int y) => MouseMoved?.Invoke(this, new MouseMoveEventArgs(x, y));

        public event EventHandler<MouseWheelEventArgs>? WheelScrolled;

        public MouseButtonEventArgs RaiseMiddleButtonPressed()
        {
            MouseButtonEventArgs args = new();
            MiddleButtonPressed?.Invoke(this, args);
            if (!args.Handled)
            {
                MiddleButtonDown?.Invoke();
            }

            return args;
        }

        public MouseWheelEventArgs RaiseWheelScrolled(int delta)
        {
            MouseWheelEventArgs args = new(delta);
            WheelScrolled?.Invoke(this, args);
            return args;
        }

        public void Dispose() => GC.SuppressFinalize(this);
    }

    private sealed partial class TestModifierKeyState :
        IModifierKeyState
    {
        event Action<bool>? IModifierKeyState.StateChanged
        {
            add
            {
            }

            remove
            {
            }
        }

        public bool IsActive { get; set; }

        public void SetKeys(List<List<int>> combinations)
        {
        }

        public void Dispose() => GC.SuppressFinalize(this);
    }
}
