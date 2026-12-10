using Elysium.Platform.Abstractions;
using Infinity.Application;
using Infinity.Application.Abstractions;
using Microsoft.Extensions.Logging.Abstractions;

namespace Infinity.Tests;

public sealed partial class PagerNavigationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NavigateToPageSuppressesForegroundFollowBeforeScrolling(bool showOverview)
    {
        List<string> operations = [];
        TestForegroundWindowCoordinator foregroundCoordinator = new(operations);
        TestNavigationScroller scroller = new(operations);
        Pager pager = new(new WindowStore(), new PanState(), scroller, new TestWorkspace(), foregroundCoordinator, NullLogger<Pager>.Instance);
        pager.NavigateToPage(2, showOverview);
        Assert.Equal(["SuppressForegroundFollow", "ScrollTo:2000"], operations);
        Assert.Equal(showOverview, scroller.RequestedOverview);
    }

    [Fact]
    public void PageIsNotCenteredWhenOffsetRoundsToPageButIsMisaligned()
    {
        PanState state = new();
        state.SetOffset(950);
        TestNavigationScroller scroller = new([]);
        scroller.SetVisualOffset(950);
        Pager pager = new(new WindowStore(), state, scroller, new TestWorkspace(), new TestForegroundWindowCoordinator(), NullLogger<Pager>.Instance);
        Assert.Equal(1, pager.CurrentPage);
        Assert.False(pager.IsPageCentered(1));
    }

    [Fact]
    public void PageIsCenteredAtItsExactOffset()
    {
        TestNavigationScroller scroller = new([]);
        scroller.SetVisualOffset(1000);
        Pager pager = new(new WindowStore(), new PanState(), scroller, new TestWorkspace(), new TestForegroundWindowCoordinator(), NullLogger<Pager>.Instance);
        Assert.True(pager.IsPageCentered(1));
    }

    private sealed partial class TestNavigationScroller(List<string> operations) :
        IScroller
    {
        public event Action? OverviewRequested
        {
            add { }
            remove { }
        }

        public event EventHandler? ScrollStopped;

        public double VisualOffset { get; private set; }

        public bool RequestedOverview { get; private set; }

        public void CancelNavigation()
        {
        }

        public void CommitPresentation()
        {
        }

        public void Dispose() => GC.SuppressFinalize(this);

        public void OnTick()
        {
        }

        public void Reposition()
        {
        }

        public void Reset()
        {
        }

        public void ScrollTo(double offset, bool animate = true, bool showOverview = false)
        {
            operations.Add($"ScrollTo:{offset}");
            VisualOffset = offset;
            RequestedOverview = showOverview;
        }

        public void SetVisualOffset(double offset) => VisualOffset = offset;

        public void Start()
        {
        }

        public void Stop() => ScrollStopped?.Invoke(this, EventArgs.Empty);
    }

    private sealed class TestWorkspace :
        IWorkspace
    {
        public event EventHandler? WorkspaceLayoutChanged;

        public int Height => 1000;

        public int Width => 1000;

        public int WorkAreaX => 0;

        public int WorkAreaY => 0;

        public IntPtr GetCurrentWorkspace()
        {
            WorkspaceLayoutChanged?.Invoke(this, EventArgs.Empty);
            return IntPtr.Zero;
        }
    }
}
