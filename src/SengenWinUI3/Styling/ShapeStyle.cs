using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

internal static class ShapeStyle
{
    internal static readonly StyleTarget<WinUI.Shapes.Shape> All = new(
        FrameworkElementStyle.Layout,
        StyleGroups.Fill<WinUI.Shapes.Shape>(),
        StyleGroups.Outline<WinUI.Shapes.Shape>(),
        StyleGroups.StrokeForm<WinUI.Shapes.Shape>());
}
