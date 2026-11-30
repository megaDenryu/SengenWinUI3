using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Rectangle が持つ項目の当て方。角の丸みは RadiusX と RadiusY を同じ半径にする。
// 塗りは本物へ直接書かず、Rectangle が RectangleFill へ渡す(色の動きと塗りの土台を、Rectangle の1か所で決めるため)。
internal static class RectangleStyle
{
    internal static readonly IStyleGroup<WinUI.Shapes.Rectangle> Corners = new StyleGroup<WinUI.Shapes.Rectangle>(
        StyleItems.CornerRadius,
        static (見た目, 本物) =>
        {
            if (見た目.CornerRadius is { } 丸み)
            {
                Px 半径 = 丸み.ToUniformRadius();
                本物.RadiusX = 半径.Value;
                本物.RadiusY = 半径.Value;
            }
        });

    // 持つ項目の印に Fill を残す。残さないと、Fill を当てたときに持たない項目の例外になる。
    internal static readonly IStyleGroup<WinUI.Shapes.Rectangle> Paint = new StyleGroup<WinUI.Shapes.Rectangle>(
        StyleItems.Fill | StyleItems.Stroke | StyleItems.StrokeThickness,
        static (見た目, 本物) =>
        {
            if (見た目.CachedStroke() is { } 輪郭) 本物.Stroke = 輪郭;
            if (見た目.StrokeThickness is { } 太さ) 本物.StrokeThickness = 太さ.Value;
        });

    internal static readonly StyleTarget<WinUI.Shapes.Rectangle> All = new(FrameworkElementStyle.Layout, Paint, ShapeStyle.StrokeForm, Corners);
}
