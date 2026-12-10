using System.Text.Json;
using Infinity.Shell;

namespace Infinity.Tests;

public sealed class SettingsTests
{
    [Fact]
    public void SystemTrayIsOffForSettingsSavedBeforeTheToggle()
    {
        Settings? settings = JsonSerializer.Deserialize("""{"StartWithWindows":true}""", SettingsJsonContext.Default.Settings);

        Assert.NotNull(settings);
        Assert.False(settings.ShowInSystemTray);
    }

    [Fact]
    public void EnabledSystemTrayPreferenceRoundTrips()
    {
        Settings settings = new() { ShowInSystemTray = true };
        string json = JsonSerializer.Serialize(settings, SettingsJsonContext.Default.Settings);

        Assert.True(JsonSerializer.Deserialize(json, SettingsJsonContext.Default.Settings)?.ShowInSystemTray);
    }

    [Fact]
    public void DesktopOverviewFeaturesAreEnabledByDefault()
    {
        Settings settings = new();
        Assert.True(settings.EnableOverviewEdgeScrolling);
        Assert.True(settings.EnableSnapAssistance);
        Assert.True(settings.ShowOverviewApplicationDock);
        Assert.True(settings.ShowOverviewKeyboardShortcutButton);
        Assert.True(settings.ShowOverviewClock);
        Assert.True(settings.ShowOverviewPageHeaders);
        Assert.True(settings.ShowOverviewSearchBox);
        Assert.True(settings.SearchWindowContents);
        Assert.True(settings.SpanCompatibleDisplays);
        Assert.Equal(DesktopOverviewBackdrop.Wallpaper, settings.OverviewBackdrop);
    }
}
