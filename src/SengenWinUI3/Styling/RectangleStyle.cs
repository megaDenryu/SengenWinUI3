using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Rectangle が持つ項目の当て方。角の丸みは RadiusX と RadiusY を同じ半径にする。
// 塗り(Fill)は本物へ直接書かない。書き手へ当てる項目として持ち、Rectangle の RectangleFill へ渡す(色の動きと塗りの土台を、Rectangle の1か所で決めるため)。
internal static class RectangleStyle
{
    internal static readonly SelfPaintedStyleTarget<WinUI.Shapes.Rectangle> All = new(
        SelfPaintedBrushItem.Fill,
        FrameworkElementStyle.Layout,
        StyleGroups.Outline<WinUI.Shapes.Rectangle>(),
        StyleGroups.StrokeForm<WinUI.Shapes.Rectangle>(),
        new StyleGroup<WinUI.Shapes.Rectangle>(
            StyleItems.CornerRadius,
            static (見た目, 本物) =>
            {
                if (見た目.CornerRadius is { } 丸み)
                {
                    Px 半径 = 丸み.ToUniformRadius();
                    本物.RadiusX = 半径.Value;
                    本物.RadiusY = 半径.Value;
                }
            }));
}
