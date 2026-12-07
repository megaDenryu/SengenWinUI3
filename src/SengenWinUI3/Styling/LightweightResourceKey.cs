namespace SengenWinUI3;

// WinUI の既定のテンプレートが引く資源名は「部品の種類 + 項目 + 状態の末尾」で組み立てる(ButtonBackgroundPointerOver は Button・Background・PointerOver)。
// 部品の種類・項目・状態の末尾の文字列は、このファイルの1か所の表だけが持つ。値の型は、ここにある定数と列挙値を組み合わせて鍵を作るので、名前の綴りを手で書かない。
// 注意: 種類・項目・状態の組み合わせが、テンプレートの実在の資源名になるかは、型では確かめられない。実在しない名前に書いても WinUI は例外を出さず、色が効かない。
internal enum LightweightResourceKind
{
    Button,
    ToggleButton,
    TextControl,
    ScrollBar,
    Slider,
}

internal static class LightweightResourceItems
{
    internal const string Background = "Background";
    internal const string Foreground = "Foreground";
    internal const string BorderBrush = "BorderBrush";
    internal const string PlaceholderForeground = "PlaceholderForeground";
    internal const string PanningThumbBackground = "PanningThumbBackground";
    internal const string ThumbBackground = "ThumbBackground";
    internal const string ThumbFill = "ThumbFill";
    internal const string TrackFill = "TrackFill";
    internal const string TrackValueFill = "TrackValueFill";
}

internal static class LightweightResourceStates
{
    internal const string Normal = "";
    internal const string PointerOver = "PointerOver";
    internal const string Pressed = "Pressed";
    internal const string Disabled = "Disabled";
    internal const string Focused = "Focused";
    internal const string Checked = "Checked";
}

internal readonly record struct LightweightResourceKey(LightweightResourceKind Kind, string Item, string State)
{
    internal string Name => $"{KindName}{Item}{State}";

    private string KindName => Kind switch
    {
        LightweightResourceKind.Button => "Button",
        LightweightResourceKind.ToggleButton => "ToggleButton",
        LightweightResourceKind.TextControl => "TextControl",
        LightweightResourceKind.ScrollBar => "ScrollBar",
        LightweightResourceKind.Slider => "Slider",
    };
}
