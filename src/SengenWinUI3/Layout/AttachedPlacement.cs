using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 親が読む子の位置1つ(WinUI の添付プロパティ)。Grid の4つと Canvas の2つの全部と、親の種類ごとの一覧を、この型の1か所だけが持つ。
// チェーンは値の1つで書き、AttachedPlacementCheck は親の種類ごとの一覧で確かめるので、位置を足すときに両方を足し忘れることは無い。
// 注意: WinUI の添付プロパティの定義を読むので、この型は画面のスレッドで初めて触る。
internal abstract class AttachedPlacement
{
    internal static readonly TypedAttachedPlacement<int> GridRow = new(WinUI.Controls.Grid.RowProperty, static 行 => 行);
    internal static readonly TypedAttachedPlacement<int> GridColumn = new(WinUI.Controls.Grid.ColumnProperty, static 列 => 列);
    internal static readonly TypedAttachedPlacement<int> GridRowSpan = new(WinUI.Controls.Grid.RowSpanProperty, static 数 => 数);
    internal static readonly TypedAttachedPlacement<int> GridColumnSpan = new(WinUI.Controls.Grid.ColumnSpanProperty, static 数 => 数);
    internal static readonly TypedAttachedPlacement<Px> CanvasLeft = new(WinUI.Controls.Canvas.LeftProperty, static 位置 => 位置.Value);
    internal static readonly TypedAttachedPlacement<Px> CanvasTop = new(WinUI.Controls.Canvas.TopProperty, static 位置 => 位置.Value);

    // 親が Grid のときだけ読まれる位置。
    internal static readonly IReadOnlyList<AttachedPlacement> GridPlacements = new AttachedPlacement[] { GridRow, GridColumn, GridRowSpan, GridColumnSpan };

    // 親が Canvas のときだけ読まれる位置。
    internal static readonly IReadOnlyList<AttachedPlacement> CanvasPlacements = new AttachedPlacement[] { CanvasLeft, CanvasTop };

    private protected AttachedPlacement(WinUI.DependencyProperty property)
    {
        Property = property;
    }

    private protected WinUI.DependencyProperty Property { get; }

    // 本物へ設定した値があるか。
    internal bool IsSet(WinUI.FrameworkElement 本物) => !ReferenceEquals(本物.ReadLocalValue(Property), WinUI.DependencyProperty.UnsetValue);
}
