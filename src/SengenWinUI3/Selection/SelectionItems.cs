namespace SengenWinUI3;

// 項目操作後の選択位置は操作が終わるまで決まらないため、項目操作中だけ同期する通知を抑える。
// SetSelectedIndex の通知は、時間の印ではなく InputValue が知っている値(最後の設定値か最後に知らせた値)との比較で除く。
internal sealed class SelectionItems
{
    private readonly IList<object> 項目List;
    private readonly Func<SelectionIndex> 今の選択位置を取る;
    private readonly InputValue<SelectionIndex> 選択;
    private bool 項目の操作中か;

    internal SelectionItems(IList<object> items, Func<SelectionIndex> getSelectedIndex, Action<SelectionIndex> setSelectedIndex)
    {
        項目List = items;
        今の選択位置を取る = getSelectedIndex;
        選択 = new(getSelectedIndex(), setSelectedIndex);
    }

    internal int Count => 項目List.Count;

    internal int IndexOf(Node child) => 項目List.IndexOf(child.Element);

    internal void SetSelectedIndex(SelectionIndex selectedIndex)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(selectedIndex.ToWinUI(), Count);
        選択.Set(selectedIndex);
    }

    internal void Insert(int index, Node child)
    {
        using 項目の操作 操作 = 項目の操作を始める();
        項目List.Insert(index, child.Element);
    }

    internal void Remove(Node child)
    {
        using 項目の操作 操作 = 項目の操作を始める();
        _ = 項目List.Remove(child.Element);
    }

    internal void Clear()
    {
        using 項目の操作 操作 = 項目の操作を始める();
        項目List.Clear();
    }

    internal void NotifyUserChange(Action<SelectionIndex> handler)
    {
        if (項目の操作中か) return;
        SelectionIndex 今の位置 = 今の選択位置を取る();
        if (選択.IsUserChange(今の位置)) handler(今の位置);
    }

    // 項目の操作は、これで始めて using で終える。終えたときに、操作で変わった選択を最後の設定値へ取り込み、旗を前の値へ戻す。
    private 項目の操作 項目の操作を始める()
    {
        bool 前の操作中か = 項目の操作中か;
        項目の操作中か = true;
        return new 項目の操作(this, 前の操作中か);
    }

    private void 操作後の選択をそろえる(bool 前の操作中か)
    {
        try
        {
            選択.Set(今の選択位置を取る());
        }
        finally
        {
            項目の操作中か = 前の操作中か;
        }
    }

    private readonly struct 項目の操作(SelectionItems 持ち主, bool 前の操作中か) : IDisposable
    {
        public void Dispose() => 持ち主.操作後の選択をそろえる(前の操作中か);
    }
}
