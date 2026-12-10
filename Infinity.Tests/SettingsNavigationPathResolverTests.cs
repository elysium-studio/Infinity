using System.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Elysium.Presentation;
using Infinity.Shell;

namespace Infinity.Tests;

public sealed partial class SettingsNavigationPathResolverTests
{
    private readonly SettingsNavigationPathResolver resolver = new();

    [Fact]
    public void InitialPathIncludesDefaultChild()
    {
        TestSetting child = new("Child");
        TestSetting root = new("Root", (ISettingViewModel[])[child]);
        IReadOnlyList<ISettingViewModel> path = resolver.GetInitialPath((ISettingViewModel[])[root]);
        Assert.Equal((ISettingViewModel[])[root, child], path);
    }

    [Fact]
    public void SelectionPathFindsNestedItemAndOpensItsDefaultChild()
    {
        TestSetting leaf = new("Leaf");
        TestSetting section = new("Section", (ISettingViewModel[])[leaf]);
        TestSetting root = new("Root", (ISettingViewModel[])[section]);
        IReadOnlyList<ISettingViewModel> path = resolver.GetSelectionPath((ISettingViewModel[])[root], section);
        Assert.Equal((ISettingViewModel[])[root, section, leaf], path);
    }

    [Fact]
    public void BreadcrumbPathReturnsToSectionDefaultChild()
    {
        TestSetting firstLeaf = new("First");
        TestSetting secondLeaf = new("Second");
        TestSetting section = new("Section", (ISettingViewModel[])[firstLeaf, secondLeaf]);
        TestSetting root = new("Root", (ISettingViewModel[])[section]);
        IReadOnlyList<ISettingViewModel> path = resolver.GetBreadcrumbPath((ISettingViewModel[])[root, section, secondLeaf], 1);
        Assert.Equal((ISettingViewModel[])[root, section, firstLeaf], path);
    }

    [Fact]
    public void BackPathRemovesOnlyCurrentItem()
    {
        TestSetting leaf = new("Leaf");
        TestSetting section = new("Section");
        TestSetting root = new("Root");
        IReadOnlyList<ISettingViewModel> path = resolver.GetBackPath((ISettingViewModel[])[root, section, leaf]);
        Assert.Equal((ISettingViewModel[])[root, section], path);
    }

    private sealed partial class TestSetting(string title,
        IReadOnlyList<ISettingViewModel>? children = null) :
        List<object>,
        ISettingViewModel
    {
        public ObservableCollectionViewModel<ISettingViewModel>? Children { get; } = children is null
            ? null
            : new(null!, null!, WeakReferenceMessenger.Default, null!, children);

        public string Title => title;

        event PropertyChangedEventHandler? INotifyPropertyChanged.PropertyChanged
        {
            add
            {
            }

            remove
            {
            }
        }

        public void Dispose()
        {
        }
    }
}
