namespace SengenWinUI3;

// 選ぶ3部品(ComboBox・ListView・RadioButtons)の、選択肢の値と位置の対応を持つ。選択肢は「値と部品の組」で入れ、選択の設定と通知は値で扱うので、
// 選択肢を足す・並べ替える・間に差し込んでも、保存した値と画面の選択は入れ替わらない。位置は、この型の中だけで使う。
// 値の一覧は本物の項目と同じ順に並べ、項目の操作はこの型を通した組でしか行わない。
internal sealed class SelectionChoices<TValue> where TValue : notnull
{
    private readonly SelectionItems 位置の側;
    private readonly IEqualityComparer<TValue> 値の比べ方;
    private readonly List<TValue> 値List = [];

    private SelectionChoices(SelectionItems 位置の側, IEqualityComparer<TValue> 値の比べ方)
    {
        this.位置の側 = 位置の側;
        this.値の比べ方 = 値の比べ方;
    }

    // 3部品が同じ形で持っていた、選択の位置を本物へ設定する ElementValue の組み立てと SelectionItems の作成を、ここへ寄せる。
    // 値の比べ方は、既定では EqualityComparer<TValue>.Default である。union のように等しさが決まっていない型は、比べ方を渡す。
    internal static SelectionChoices<TValue> For<TControl>(TControl 本物, IList<object> items, Func<TControl, int> 選択位置を取る, Action<TControl, int> 選択位置を設定する, IEqualityComparer<TValue>? valueComparer)
    {
        ElementValue<TControl, SelectionIndex> 選択の設定 = new(本物,
            (部品, 今の位置) => 選択位置を取る(部品) == 今の位置.ToWinUI(),
            (部品, 新しい位置) => 選択位置を設定する(部品, 新しい位置.ToWinUI()));
        return new(new SelectionItems(items, () => SelectionIndex.FromWinUI(選択位置を取る(本物)), 選択の設定.Set), valueComparer ?? EqualityComparer<TValue>.Default);
    }

    internal void Insert(int index, TValue value, Node content)
    {
        if (値List.Contains(value, 値の比べ方)) System.Diagnostics.Trace.TraceWarning($"選択肢の値 {value} がすでにある。値で選択を設定すると、先に入れた選択肢が選ばれる");
        位置の側.Insert(index, content);
        値List.Insert(index, value);
    }

    // 子が Detach か Destroy で離れるとき、親から呼ばれる。
    internal void Remove(Node content)
    {
        int 位置 = 位置の側.IndexOf(content);
        if (位置 < 0) return;
        位置の側.Remove(content);
        値List.RemoveAt(位置);
    }

    internal void Clear()
    {
        位置の側.Clear();
        値List.Clear();
    }

    internal int Count => 位置の側.Count;

    // 無い値は選択を変えず、Trace の警告にする(例外にしない。選択肢を足す前後の順序の誤りで画面の組み立てを落とさない)。
    internal void Select(TValue value)
    {
        int 位置 = 値List.FindIndex(登録済みの値 => 値の比べ方.Equals(登録済みの値, value));
        if (位置 < 0)
        {
            System.Diagnostics.Trace.TraceWarning($"選択肢に値 {value} が無いので、選択を変えない");
            return;
        }
        位置の側.SetSelectedIndex(SelectionIndex.FromWinUI(位置));
    }

    internal void ClearSelection() => 位置の側.SetSelectedIndex(new NoSelection());

    // 未選択へ変わった通知は、値が無いので渡さない。
    internal void NotifyUserChange(Action<TValue> handler) =>
        位置の側.NotifyUserChange(位置 =>
        {
            if (位置 is SelectedIndex 選択済み && 選択済み.Index < 値List.Count) handler(値List[選択済み.Index]);
        });
}
