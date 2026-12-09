using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Grid の子の位置(GridRow・GridColumn・GridRowSpan・GridColumnSpan)と Canvas の子の位置(CanvasLeft・CanvasTop)は WinUI の添付プロパティであり、
// 親が Grid・Canvas でないと WinUI は黙って無視し、Grid の定義の数以上の行・列の番号は黙って端へ寄せる。
// 子を親へ入れたときと、親を持つ部品の位置を設定したときに、この1か所で確かめて Trace の警告にする(例外にしない)。
internal static class AttachedPlacementCheck
{
    private static readonly PlacementParentKind[] 親の種類の全部 = Enum.GetValues<PlacementParentKind>();

    // 子を親へ入れた後に呼ぶ。位置を読む親なら、読む種類の位置を親に確かめさせ、読まない種類の位置が設定してあれば無視されると知らせる。
    internal static void WarnIfIgnored(Node 親, Node 子)
    {
        WinUI.FrameworkElement 子の本物 = 子.Element;
        PlacementParentKind? 読む種類 = null;
        if (親 is IPlacementParent 位置を読む親)
        {
            位置を読む親.WarnIfOutside(子の本物);
            読む種類 = 位置を読む親.ReadsPlacement;
        }
        foreach (PlacementParentKind 種類 in 親の種類の全部)
        {
            if (種類 != 読む種類 && 設定してあるか(子の本物, AttachedPlacement.ReadBy(種類)))
            {
                System.Diagnostics.Trace.TraceWarning($"{子.GetType().Name} に {種類} の位置を設定したが、親の {親.GetType().Name} は {種類} の位置を読まないので、WinUI は無視する");
            }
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

    private static bool 設定してあるか(WinUI.FrameworkElement 本物, IReadOnlyList<AttachedPlacement> 位置List) =>
        位置List.Any(位置 => 位置.IsSet(本物));
}
