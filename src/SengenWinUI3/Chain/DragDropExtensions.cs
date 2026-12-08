namespace SengenWinUI3;

/// <summary>ドラッグ&ドロップでデータを受けるチェーン。受けた部品をそのままの型で返す。</summary>
public static class DragDropExtensions
{
    // WinUI がドロップを届けるのは、AllowDrop が true で、DragOver の処理が None 以外の操作を返し、Drop を購読しているときだけである。
    // 1つ欠けても WinUI は例外を出さず黙って何も起こさないので、3つをこの1つの入口でまとめて設定し、別々に設定する口を持たない。

    /// <summary>
    /// 部品がドロップを受けるようにする。ドラッグされているデータが部品の上にあるあいだ <paramref name="onDragOver"/> を呼び、それが返した操作だけをドロップできる(受け入れない場合は <see cref="DataPackageOperation.None"/> を返す)。
    /// 操作は処理が返った時点で WinUI へ渡すので、返した後に決める口は無い。ドロップされたら <paramref name="onDrop"/> を呼ぶ。同じ部品への2回目の登録は例外になる。
    /// </summary>
    public static T OnDrop<T>(this T node, Func<DragOverInput, DataPackageOperation> onDragOver, Action<DragInput> onDrop) where T : Node
    {
        node.ThrowIfDestroyed();
        WiringReservation 予約 = node.ReserveWiring(nameof(OnDrop)); // 2つの購読は1つの機能なので、1つの名前を予約して、両方を購読してから印を付ける
        node.WireEventOfOwnElement(node.Element, NodeDragEvents.DragOver, 出来事 => 出来事.AcceptedOperation = onDragOver(new DragOverInput(出来事)).ToWinUI());
        node.WireEventOfOwnElement(node.Element, NodeDragEvents.Drop, 出来事 => onDrop(new DragInput(出来事)));
        node.Element.AllowDrop = true;
        予約.Commit();
        return node;
    }
}
