namespace SengenWinUI3;

// 本物の値が変わったと知らせる出来事を、入力の値と1組で持つ。出来事を配線できるのは、出来事つきで作ったこの型だけである。
// 出来事を持たない InputValue(選ぶ部品の項目の操作が使う)は、WireUserChange を持たないので、配線できない値に配線を呼べない。
internal sealed class WiredInputValue<TValue>
{
    private readonly InputValue<TValue> 値;
    private readonly Action<ILifetimeOwner, string, Action> 変わった知らせを配線する;

    internal WiredInputValue(InputValue<TValue> value, Action<ILifetimeOwner, string, Action> wireChanged)
    {
        値 = value;
        変わった知らせを配線する = wireChanged;
    }

    internal void Set(TValue value) => 値.Set(value);

    // 出来事を配線する。来たら、本物から今の値を読み直し、利用者の変更のときだけ知らせる先を呼ぶ。同じ名前の2回目の登録は例外になる。
    internal void WireUserChange(ILifetimeOwner 持ち主, string 出来事の名前, Action<TValue> 知らせる先) =>
        変わった知らせを配線する(持ち主, 出来事の名前, () => 値.NotifyIfUserChange(知らせる先));
}

// 入力の部品が、InputValue の作成と、変わった知らせの出来事の組み立てを1文で済ませるための作成口。
internal static class WiredInputValue
{
    // changed は、本物の値が変わったと知らせる出来事である。そのほかの引数は InputValue.Create と同じである。
    internal static WiredInputValue<TValue> Create<TTarget, TValue, THandler>(
        TTarget 設定する先,
        TValue 初期値,
        Func<TTarget, TValue> 本物から読む,
        Action<TTarget, TValue> 本物へ設定する,
        EventBinding<TTarget, THandler, EventArgs> changed,
        Func<TTarget, TValue, TValue>? coerce = null,
        IEqualityComparer<TValue>? comparer = null) =>
        new(
            InputValue.Create(設定する先, 初期値, 本物から読む, 本物へ設定する, coerce, comparer),
            (持ち主, 出来事の名前, 変わったとき) => 持ち主.WireEvent(出来事の名前, 設定する先, changed, 変わったとき));
}
