using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 複数の種類の部品が同じ形で持つ項目(余白・背景・文字・枠)の当て方の作り手。項目の印と Style からの読み出しを項目ごとに1か所へ置き、部品ごとの当て方は、本物へ置く処理だけを渡す。
// 本物の型どうしに共通の基底が無い(Border・Control・Grid・StackPanel が Padding をそれぞれ持つ)ので、本物へ置く処理を引数で受ける。
// 図形の項目(塗り・輪郭・線の形)は、本物が Shape の共通の基底を持つので、本物へ置く処理を受けず、TElement を Shape の派生に絞って Shape のプロパティへ置く。ShapeStyle と RectangleStyle が、それぞれ自分の群を作る(同じ群を共有しないので、宣言の順に依存しない)。
internal static partial class StyleGroups
{
    internal static IStyleGroup<TElement> Padding<TElement>(Action<TElement, WinUI.Thickness> 本物へ置く) => new StyleGroup<TElement>(
        StyleItems.Padding,
        (見た目, 本物) =>
        {
            if (見た目.Padding is { } 内側の余白) 本物へ置く(本物, 内側の余白.ToWinUI());
        });

    internal static IStyleGroup<TElement> Background<TElement>(Action<TElement, WinUI.Media.Brush> 本物へ置く) => new StyleGroup<TElement>(
        StyleItems.Background,
        (見た目, 本物) =>
        {
            if (見た目.CachedBackground() is { } 背景) 本物へ置く(本物, 背景);
        });

    internal static IStyleGroup<TElement> Foreground<TElement>(Action<TElement, WinUI.Media.Brush> 本物へ置く) => new StyleGroup<TElement>(
        StyleItems.Foreground,
        (見た目, 本物) =>
        {
            if (見た目.CachedForeground() is { } 文字の色) 本物へ置く(本物, 文字の色);
        });

    internal static IStyleGroup<TElement> BorderBrush<TElement>(Action<TElement, WinUI.Media.Brush> 本物へ置く) => new StyleGroup<TElement>(
        StyleItems.BorderBrush,
        (見た目, 本物) =>
        {
            if (見た目.CachedBorderBrush() is { } 枠線の色) 本物へ置く(本物, 枠線の色);
        });

    internal static IStyleGroup<TElement> BorderThickness<TElement>(Action<TElement, WinUI.Thickness> 本物へ置く) => new StyleGroup<TElement>(
        StyleItems.BorderThickness,
        (見た目, 本物) =>
        {
            if (見た目.BorderThickness is { } 枠線の太さ) 本物へ置く(本物, 枠線の太さ.ToWinUI());
        });

    internal static IStyleGroup<TElement> CornerRadius<TElement>(Action<TElement, WinUI.CornerRadius> 本物へ置く) => new StyleGroup<TElement>(
        StyleItems.CornerRadius,
        (見た目, 本物) =>
        {
            if (見た目.CornerRadius is { } 丸み) 本物へ置く(本物, 丸み.ToWinUI());
        });

    internal static IStyleGroup<TElement> FontSize<TElement>(Action<TElement, double> 本物へ置く) => new StyleGroup<TElement>(
        StyleItems.FontSize,
        (見た目, 本物) =>
        {
            if (見た目.FontSize is { } 文字の大きさ) 本物へ置く(本物, 文字の大きさ.Value);
        });

    internal static IStyleGroup<TElement> FontWeight<TElement>(Action<TElement, Windows.UI.Text.FontWeight> 本物へ置く) => new StyleGroup<TElement>(
        StyleItems.FontWeight,
        (見た目, 本物) =>
        {
            if (見た目.FontWeight is { } 文字の太さ) 本物へ置く(本物, 文字の太さ.ToWinUI());
        });

    internal static IStyleGroup<TElement> FontFamily<TElement>(Action<TElement, WinUI.Media.FontFamily> 本物へ置く) => new StyleGroup<TElement>(
        StyleItems.FontFamily,
        (見た目, 本物) =>
        {
            if (見た目.CachedFontFamily() is { } フォント) 本物へ置く(本物, フォント);
        });

    internal static IStyleGroup<TElement> CharacterSpacing<TElement>(Action<TElement, int> 本物へ置く) => new StyleGroup<TElement>(
        StyleItems.CharacterSpacing,
        (見た目, 本物) =>
        {
            if (見た目.CharacterSpacing is { } 文字間隔) 本物へ置く(本物, 文字間隔.ToCharacterSpacing());
        });

    internal static IStyleGroup<TElement> Fill<TElement>() where TElement : WinUI.Shapes.Shape => new StyleGroup<TElement>(
        StyleItems.Fill,
        (見た目, 本物) =>
        {
            if (見た目.CachedFill() is { } 塗り) 本物.Fill = 塗り;
        });

    internal static IStyleGroup<TElement> Outline<TElement>() where TElement : WinUI.Shapes.Shape => new StyleGroup<TElement>(
        StyleItems.Stroke | StyleItems.StrokeThickness,
        (見た目, 本物) =>
        {
            if (見た目.CachedStroke() is { } 輪郭) 本物.Stroke = 輪郭;
            if (見た目.StrokeThickness is { } 太さ) 本物.StrokeThickness = 太さ.Value;
        });

    internal static IStyleGroup<TElement> StrokeForm<TElement>() where TElement : WinUI.Shapes.Shape => new StyleGroup<TElement>(
        StyleItems.StrokeLineCap | StyleItems.StrokeLineJoin,
        (見た目, 本物) =>
        {
            if (見た目.StrokeLineCap is { } 端)
            {
                本物.StrokeStartLineCap = 端.ToWinUI();
                本物.StrokeEndLineCap = 端.ToWinUI();
            }
            if (見た目.StrokeLineJoin is { } 角) 本物.StrokeLineJoin = 角.ToWinUI();
        });
}
