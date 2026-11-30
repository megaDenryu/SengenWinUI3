using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Rectangle が持つ項目の当て方。角の丸みは RadiusX と RadiusY を同じ半径にする。
// 塗り(Fill)は本物へ直接書かない。持つ項目の印だけを持ち、Rectangle が RectangleFill へ渡して当てる(色の動きと塗りの土台を、Rectangle の1か所で決めるため)。
internal static class RectangleStyle
{
    internal static readonly StyleTarget<WinUI.Shapes.Rectangle> All = new(
        StyleItems.Fill, // Fill は Rectangle が RectangleFill へ渡して当てる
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
