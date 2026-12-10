namespace Infinity.Shell;

public sealed record ModifierKeyLabel(string Text,
    bool IsSymbol = false,
    string? ToolTip = null)
{
    public string FontFamily => IsSymbol ? "Segoe Fluent Icons" : "XamlAutoFontFamily";
}
