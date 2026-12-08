namespace SengenWinUI3;

/// <summary>Grid の子の行・列・またぐ区画の数を指定するチェーン。元の具象型を保つ。親が Grid でないときと、番号が Grid の定義の数以上のときは、子を入れたとき(親を持つなら設定したとき)に Trace の警告を出す。</summary>
public static class GridPlacementExtensions
{
    /// <summary>子の行を0から数えた番号で指定する。</summary>
    public static T GridRow<T>(this T node, int row) where T : Node =>
        AttachedPlacement.GridRow.Write(node, row);

    /// <summary>子の列を0から数えた番号で指定する。</summary>
    public static T GridColumn<T>(this T node, int column) where T : Node =>
        AttachedPlacement.GridColumn.Write(node, column);

    /// <summary>子がまたぐ行の数を指定する。</summary>
    public static T GridRowSpan<T>(this T node, int rowSpan) where T : Node =>
        AttachedPlacement.GridRowSpan.Write(node, rowSpan);

    /// <summary>子がまたぐ列の数を指定する。</summary>
    public static T GridColumnSpan<T>(this T node, int columnSpan) where T : Node =>
        AttachedPlacement.GridColumnSpan.Write(node, columnSpan);
}
