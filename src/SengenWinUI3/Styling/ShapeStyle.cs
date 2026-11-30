using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

internal static class ShapeStyle
{
    internal static readonly IStyleGroup<WinUI.Shapes.Shape> Fill = new StyleGroup<WinUI.Shapes.Shape>(
        StyleItems.Fill,
        static (見た目, 本物) =>
        {
            if (見た目.CachedFill() is { } 塗り) 本物.Fill = 塗り;
        });

    internal static readonly IStyleGroup<WinUI.Shapes.Shape> Outline = new StyleGroup<WinUI.Shapes.Shape>(
        StyleItems.Stroke | StyleItems.StrokeThickness,
        static (見た目, 本物) =>
        {
            if (見た目.CachedStroke() is { } 輪郭) 本物.Stroke = 輪郭;
            if (見た目.StrokeThickness is { } 太さ) 本物.StrokeThickness = 太さ.Value;
        });

    internal static readonly IStyleGroup<WinUI.Shapes.Shape> StrokeForm = new StyleGroup<WinUI.Shapes.Shape>(
        StyleItems.StrokeLineCap | StyleItems.StrokeLineJoin,
        static (見た目, 本物) =>
        {
            if (見た目.StrokeLineCap is { } 端)
            {
                本物.StrokeStartLineCap = 端.ToWinUI();
                本物.StrokeEndLineCap = 端.ToWinUI();
            }
            if (見た目.StrokeLineJoin is { } 角) 本物.StrokeLineJoin = 角.ToWinUI();
        });

    // 注意: All は Fill・Outline・StrokeForm より後に宣言する。前に書くと null が渡り、StyleTarget の作成で例外になる(Outline と StrokeForm は Rectangle も使うので、All の中へ入れていない)。
    internal static readonly StyleTarget<WinUI.Shapes.Shape> All = new(FrameworkElementStyle.Layout, Fill, Outline, StrokeForm);
}
