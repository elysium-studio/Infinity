namespace Infinity.Shell;

public readonly record struct DesktopOverviewRefreshBatch(bool Synchronise,
    bool Layout,
    IReadOnlyList<nint> Windows);
