using System.Collections;
using System.ComponentModel;
using Elysium.Presentation;

namespace Infinity.Shell;

public interface ISettingViewModel :
    IEnumerable,
    IDisposable,
    INotifyPropertyChanged
{
    ObservableCollectionViewModel<ISettingViewModel>? Children => null;

    string Glyph => string.Empty;

    string RouteSegment => GetType().Name;

    string Title => string.Empty;
}
