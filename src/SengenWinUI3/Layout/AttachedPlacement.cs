using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 親が読む子の位置1つ(WinUI の添付プロパティ)。位置は読む親の種類を持ち、作られるときに、その種類の一覧へ自分で入る。
// チェーンは値の1つで書き、AttachedPlacementCheck は ReadBy で親の種類ごとの一覧を読んで確かめる。一覧は位置が自分で入って作るので、位置を足すときに一覧へ足し忘れることは無い。
// 注意: 親の種類ごとの一覧は、位置の static の値より前に宣言する。static の初期化は宣言の順に進み、位置が作られるときに一覧へ入るため。
// 注意: WinUI の添付プロパティの定義を読むので、この型は画面のスレッドで初めて触る。
internal abstract class AttachedPlacement
{
    private static readonly Dictionary<PlacementParentKind, List<AttachedPlacement>> 親の種類ごとの位置 = new();

    internal static readonly TypedAttachedPlacement<int> GridRow = new(PlacementParentKind.Grid, WinUI.Controls.Grid.RowProperty, static 行 => 行);
    internal static readonly TypedAttachedPlacement<int> GridColumn = new(PlacementParentKind.Grid, WinUI.Controls.Grid.ColumnProperty, static 列 => 列);
    internal static readonly TypedAttachedPlacement<int> GridRowSpan = new(PlacementParentKind.Grid, WinUI.Controls.Grid.RowSpanProperty, static 数 => 数);
    internal static readonly TypedAttachedPlacement<int> GridColumnSpan = new(PlacementParentKind.Grid, WinUI.Controls.Grid.ColumnSpanProperty, static 数 => 数);
    internal static readonly TypedAttachedPlacement<Px> CanvasLeft = new(PlacementParentKind.Canvas, WinUI.Controls.Canvas.LeftProperty, static 位置 => 位置.Value);
    internal static readonly TypedAttachedPlacement<Px> CanvasTop = new(PlacementParentKind.Canvas, WinUI.Controls.Canvas.TopProperty, static 位置 => 位置.Value);

    private protected AttachedPlacement(PlacementParentKind parentKind, WinUI.DependencyProperty property)
    {
        Property = property;
        if (!親の種類ごとの位置.TryGetValue(parentKind, out List<AttachedPlacement>? 一覧))
        {
            一覧 = new();
            親の種類ごとの位置[parentKind] = 一覧;
        }
        一覧.Add(this);
    }

    private protected WinUI.DependencyProperty Property { get; }

    // 親の種類が読む位置の全部。
    internal static IReadOnlyList<AttachedPlacement> ReadBy(PlacementParentKind parentKind) =>
        親の種類ごとの位置.TryGetValue(parentKind, out List<AttachedPlacement>? 一覧) ? 一覧 : Array.Empty<AttachedPlacement>();

    // 本物へ設定した値があるか。
    internal bool IsSet(WinUI.FrameworkElement 本物) => !ReferenceEquals(本物.ReadLocalValue(Property), WinUI.DependencyProperty.UnsetValue);
}
