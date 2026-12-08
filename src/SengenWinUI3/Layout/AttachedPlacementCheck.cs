using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Grid の子の位置(GridRow・GridColumn・GridRowSpan・GridColumnSpan)と Canvas の子の位置(CanvasLeft・CanvasTop)は WinUI の添付プロパティであり、
// 親が Grid・Canvas でないと WinUI は黙って無視し、Grid の定義の数以上の行・列の番号は黙って端へ寄せる。
// 子を親へ入れたときと、親を持つ部品の位置を設定したときに、この1か所で確かめて Trace の警告にする(例外にしない)。
internal static class AttachedPlacementCheck
{
    // 注意: WinUI の添付プロパティの定義を読むので、この型は画面のスレッドで子を入れるときに初めて触る。
    private static readonly WinUI.DependencyProperty[] Gridの位置List =
        [WinUI.Controls.Grid.RowProperty, WinUI.Controls.Grid.ColumnProperty, WinUI.Controls.Grid.RowSpanProperty, WinUI.Controls.Grid.ColumnSpanProperty];

    private static readonly WinUI.DependencyProperty[] Canvasの位置List = [WinUI.Controls.Canvas.LeftProperty, WinUI.Controls.Canvas.TopProperty];

    // 子を親へ入れた後に呼ぶ。
    internal static void WarnIfIgnored(Node 親, Node 子)
    {
        WinUI.FrameworkElement 子の本物 = 子.Element;
        if (親 is Grid 格子)
        {
            格子.WarnIfOutsideDefinitions(子の本物);
        }
        else if (設定してあるか(子の本物, Gridの位置List))
        {
            System.Diagnostics.Trace.TraceWarning($"{子.GetType().Name} に GridRow などを設定したが、親の {親.GetType().Name} は Grid でないので、WinUI は無視する");
        }
        if (親 is not Canvas && 設定してあるか(子の本物, Canvasの位置List))
        {
            System.Diagnostics.Trace.TraceWarning($"{子.GetType().Name} に CanvasLeft・CanvasTop を設定したが、親の {親.GetType().Name} は Canvas でないので、WinUI は無視する");
        }
    }

    // 位置を設定した後に呼ぶ。親がまだ無ければ何もせず、入れるときに確かめる。
    internal static void WarnIfIgnoredByParent(Node 子)
    {
        if (本物の親(子) is Node 親) WarnIfIgnored(親, 子);
    }

    // Component の根の本物は、Component の本物として Component の親が入れるので、Component を飛ばしてたどる。
    private static Node? 本物の親(Node 子)
    {
        Node? 親 = 子.ParentNode;
        while (親 is Component 包み)
        {
            親 = 包み.ParentNode;
        }
        return 親;
    }

    private static bool 設定してあるか(WinUI.FrameworkElement 本物, WinUI.DependencyProperty[] 位置List) =>
        位置List.Any(位置 => !ReferenceEquals(本物.ReadLocalValue(位置), WinUI.DependencyProperty.UnsetValue));

}
