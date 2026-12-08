namespace SengenWinUI3;

// 本物に今ある値として最後に知った値(プログラムが設定した値か、利用者の変更として知らせた値)を持ち、通知が Set の後に届く場合も、知っている値と同じ現在値を通知し直さない。
// 本物の値の読み方・書き方・本物が受け入れる値への揃え方・等しさの比べ方をこの型が1つずつ持つので、設定のときも通知のときも、同じ読み方と同じ比べ方を使う。
// 利用者の変更を知らせたら、その値を知っている値にする。比べる相手を最後に設定した値のままにすると、利用者が最後に設定した値へ戻した変更を知らせられないためである。
// 注意: 最後に設定した値 には、利用者の変更として知らせた値も入る。
internal sealed class InputValue<TValue>
{
    private readonly Func<TValue> 本物から読む;
    private readonly Action<TValue> 本物へ設定する;
    private readonly Func<TValue, TValue> 本物が受け入れる値へ揃える;
    private readonly IEqualityComparer<TValue> 比べ方;
    private TValue 最後に設定した値;

    internal InputValue(TValue initialValue, Func<TValue> read, Action<TValue> write, Func<TValue, TValue> coerce, IEqualityComparer<TValue> comparer)
    {
        最後に設定した値 = initialValue;
        本物から読む = read;
        本物へ設定する = write;
        本物が受け入れる値へ揃える = coerce;
        比べ方 = comparer;
    }

    // 本物が範囲などへ収める値は、先に揃えてから知っている値にする。本物と等しい値は、本物へ書かない。
    internal void Set(TValue value)
    {
        TValue 揃えた値 = 本物が受け入れる値へ揃える(value);
        TValue 前の値 = 最後に設定した値;
        最後に設定した値 = 揃えた値; // 設定中に同期して届く通知も同じ比較で除く
        try
        {
            if (!比べ方.Equals(本物から読む(), 揃えた値))
            {
                本物へ設定する(揃えた値);
            }
        }
        catch
        {
            最後に設定した値 = 前の値;
            throw;
        }
    }

    // 古い出来事の引数ではなく、本物から読み直した現在値で判断する。知っている値と違えば利用者の変更とし、その値を知っている値にして、知らせる先へ現在値を渡す。
    internal void NotifyIfUserChange(Action<TValue> notify)
    {
        TValue 現在値 = 本物から読む();
        if (比べ方.Equals(最後に設定した値, 現在値))
        {
            return;
        }
        最後に設定した値 = 現在値;
        notify(現在値);
    }

    // 本物の側で変わった値(選ぶ部品の項目の操作が変える選択)を、通知せずに知っている値として取り込む。
    internal void AdoptElementValue() => 最後に設定した値 = 本物から読む();
}

// 入力の部品が、本物の読み方と書き方・InputValue の組み立て・初期値の設定を1文で済ませるための作成口。
internal static class InputValue
{
    // 初期値を InputValue と本物へ1回だけ渡させる。初期値の設定が例外なら、そのまま投げる。
    // coerce は、本物が範囲などへ収める値を、設定する前に同じ規則で揃える(Slider と NumberBox)。渡さなければ揃えない。comparer を渡さなければ、既定の比べ方を使う。
    internal static InputValue<TValue> Create<TTarget, TValue>(
        TTarget 設定する先,
        TValue 初期値,
        Func<TTarget, TValue> 本物から読む,
        Action<TTarget, TValue> 本物へ設定する,
        Func<TTarget, TValue, TValue>? coerce = null,
        IEqualityComparer<TValue>? comparer = null)
    {
        InputValue<TValue> 入力値 = new(
            初期値,
            () => 本物から読む(設定する先),
            値 => 本物へ設定する(設定する先, 値),
            値 => coerce is null ? 値 : coerce(設定する先, 値),
            comparer ?? EqualityComparer<TValue>.Default);
        入力値.Set(初期値);
        return 入力値;
    }
}
