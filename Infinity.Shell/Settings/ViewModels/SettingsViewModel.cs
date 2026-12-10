using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Elysium.Application.Abstractions;
using Elysium.Presentation;

namespace Infinity.Shell;

public sealed partial class SettingsViewModel :
    ObservableCollectionViewModel<ISettingViewModel>
{
    private readonly Func<ISettingViewModel, SettingsBreadcrumbViewModel> createBreadcrumb;

    [ObservableProperty]
    private ISettingViewModel? currentView;

    public SettingsViewModel(IServiceProvider provider,
        IServiceFactory factory,
        IMessenger messenger,
        IDisposer disposer,
        IEnumerable<ISettingViewModel> items) : base(provider, factory, messenger, disposer, items)
    {
        BreadcrumbItems = new(provider, factory, messenger, disposer);
        createBreadcrumb = item => new(provider, factory, messenger, disposer, item.Title);
        CurrentView = SelectedItem;
    }

    public ObservableCollectionViewModel<SettingsBreadcrumbViewModel> BreadcrumbItems { get; }

    public void SetBreadcrumbs(IEnumerable<ISettingViewModel> path)
    {
        BreadcrumbItems.Clear();
        BreadcrumbItems.AddRange(path.Select(createBreadcrumb));
    }

    public void NavigateTo(ISettingViewModel? viewModel) => CurrentView = viewModel;

    public override void Dispose()
    {
        BreadcrumbItems.Dispose();
        base.Dispose();
    }
}
