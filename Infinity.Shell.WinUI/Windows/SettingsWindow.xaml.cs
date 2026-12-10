using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Elysium.Application.Abstractions;
using Elysium.Presentation.Abstractions;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.Graphics;

namespace Infinity.Shell.WinUI;

public sealed partial class SettingsWindow :
    Window
{
    private const int WindowWidth = 1100;

    private const int WindowHeight = 680;

    private readonly IApplicationLifetime applicationLifetime;

    private readonly INavigator navigator;

    private readonly SettingsNavigationPathResolver navigationPathResolver;

    private readonly List<ISettingViewModel> navigationPath = [];

    private bool isAboutDialogOpen;

    private bool isClosing;

    private bool isQuitDialogOpen;

    private bool isTourOpening;

    public SettingsWindow(IApplicationLifetime applicationLifetime,
        INavigator navigator,
        SettingsNavigationPathResolver navigationPathResolver)
    {
        this.applicationLifetime = applicationLifetime;
        this.navigator = navigator;
        this.navigationPathResolver = navigationPathResolver;

        InitializeComponent();

        Title = "Infinity";
        Closed += HandleClosed;
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "Infinity.ico"));
        OverlappedPresenter presenter = (OverlappedPresenter)AppWindow.Presenter;
        presenter.IsResizable = false;
        presenter.IsMinimizable = false;
        presenter.IsMaximizable = false;
        DisplayArea displayArea = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary);
        int centeredX = displayArea.WorkArea.X + (displayArea.WorkArea.Width / 2) - (WindowWidth / 2);
        int centeredY = displayArea.WorkArea.Y + (displayArea.WorkArea.Height / 2) - (WindowHeight / 2);
        AppWindow.MoveAndResize(new RectInt32(centeredX, centeredY, WindowWidth, WindowHeight));
    }

    public ObservableCollection<string> BreadcrumbItems { get; } = [];

    public SettingsViewModel ViewModel => field ??= (SettingsViewModel)((FrameworkElement)Content).DataContext;

    public static IconElement? CreateNavigationIcon(string glyph) => string.IsNullOrEmpty(glyph) ? null : new FontIcon { Glyph = glyph };

    private void HandleLoaded(object sender, RoutedEventArgs args)
    {
        if (!isClosing && ((FrameworkElement)Content).DataContext is SettingsViewModel)
        {
            Navigate(navigationPathResolver.GetInitialPath(ViewModel));
        }
    }

    private void HandleNavigationSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (isClosing || args.SelectedItem is not ISettingViewModel selectedItem || ReferenceEquals(selectedItem, ViewModel.CurrentView))
        {
            return;
        }

        IReadOnlyList<ISettingViewModel> path = navigationPathResolver.GetSelectionPath(ViewModel, selectedItem);
        if (path.Count == 0)
        {
            return;
        }

        Navigate(path);
    }

    private async void HandleQuitTapped(object sender, TappedRoutedEventArgs args)
    {
        if (isQuitDialogOpen)
        {
            return;
        }

        isQuitDialogOpen = true;
        try
        {
            NavigationParameters parameters = CreateDialogParameters();
            await navigator.NavigateAsync(nameof(QuitDialog), parameters: parameters);
            if (parameters.Result is NavigationDialogResult.Primary)
            {
                DispatcherQueue.TryEnqueue(QuitAsync);
                return;
            }
        }
        finally
        {
            isQuitDialogOpen = false;
        }
    }

    private async void QuitAsync()
    {
        isClosing = true;
        QuitInfinityNavigationItem.IsEnabled = false;
        Close();
        await applicationLifetime.ExitAsync();
    }

    private async void HandleAboutTapped(object sender, TappedRoutedEventArgs args)
    {
        if (isAboutDialogOpen)
        {
            return;
        }

        isAboutDialogOpen = true;
        try
        {
            await navigator.NavigateAsync(nameof(AboutDialog), parameters: CreateDialogParameters());
        }
        finally
        {
            isAboutDialogOpen = false;
        }
    }

    private async void HandleTourTapped(object sender, TappedRoutedEventArgs args)
    {
        if (isTourOpening)
        {
            return;
        }

        isTourOpening = true;
        TourNavigationItem.IsEnabled = false;
        try
        {
            await navigator.NavigateAsync("TourWindow");
        }
        finally
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                isTourOpening = false;
                if (!isClosing)
                {
                    TourNavigationItem.IsEnabled = true;
                }
            });
        }
    }

    private NavigationParameters CreateDialogParameters()
    {
        NavigationParameters parameters = new();
        parameters.Set("XamlRoot", ((FrameworkElement)Content).XamlRoot);
        return parameters;
    }

    private void HandleBackRequested(TitleBar sender, object args) => GoBack();

    private void HandleBreadcrumbItemClicked(BreadcrumbBar sender, BreadcrumbBarItemClickedEventArgs args)
    {
        if (args.Index < 0 || args.Index >= navigationPath.Count - 1)
        {
            return;
        }

        IReadOnlyList<ISettingViewModel> path = navigationPathResolver.GetBreadcrumbPath(navigationPath, args.Index);
        Navigate(path);
    }

    private void HandleClosed(object sender, WindowEventArgs args)
    {
        isClosing = true;
        navigationPath.Clear();
        Closed -= HandleClosed;
    }

    private void GoBack()
    {
        if (navigationPath.Count < 2)
        {
            return;
        }

        IReadOnlyList<ISettingViewModel> path = navigationPathResolver.GetBackPath(navigationPath);
        Navigate(path);
    }

    private void Navigate(IReadOnlyList<ISettingViewModel> path)
    {
        if (isClosing || path.Count == 0)
        {
            return;
        }

        navigationPath.Clear();
        navigationPath.AddRange(path);
        BreadcrumbItems.Clear();
        foreach (ISettingViewModel item in path)
        {
            BreadcrumbItems.Add(item.Title);
        }

        ViewModel.NavigateTo(path[^1]);
        SettingsNavigation.SelectedItem = path[^1];

        bool canGoBack = path.Count > 2;
        AppTitleBar.IsBackButtonEnabled = canGoBack;
        AppTitleBar.IsBackButtonVisible = canGoBack;
    }
}
