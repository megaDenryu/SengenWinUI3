namespace SengenWinUI3;

// 本物に今ある値として最後に知った値(プログラムが設定した値か、利用者の変更として知らせた値)を持ち、通知が Set の後に届く場合も、知っている値と同じ現在値を通知し直さない。
// 利用者の変更を知らせたら、その値を知っている値にする。比べる相手を最後に設定した値のままにすると、利用者が最後に設定した値へ戻した変更を知らせられないためである。
// 注意: 最後に設定した値 には、利用者の変更として知らせた値も入る。
internal sealed class InputValue<TValue>(TValue initialValue, Action<TValue> setValue)
{
    private TValue 最後に設定した値 = initialValue;

    internal void Set(TValue value)
    {
        TValue 前の値 = 最後に設定した値;
        最後に設定した値 = value; // 設定中に同期して届く通知も同じ比較で除く
        try
        {
            setValue(value);
        }
        catch
        {
            最後に設定した値 = 前の値;
            throw;
        }
    }

    // 古い出来事の引数ではなく、本物から読み直した現在値を渡す。知っている値と違えば利用者の変更とし、その値を知っている値にして true を返す。true を受けた呼び元は必ず知らせる。
    internal bool IsUserChange(TValue currentValue)
    {
        if (EqualityComparer<TValue>.Default.Equals(最後に設定した値, currentValue))
        {
            return false;
        }
        最後に設定した値 = currentValue;
        return true;
    }
}

// 入力の部品が、本物への設定・InputValue の組み立て・初期値の設定を1文で済ませるための作成口。
internal static class InputValue
{
    // 初期値を InputValue と本物へ1回だけ渡させる。初期値の設定が例外なら、そのまま投げる。
    internal static InputValue<TValue> Create<TTarget, TValue>(
        TTarget 設定する先,
        TValue 初期値,
        Func<TTarget, TValue, bool> 本物と等しいか,
        Action<TTarget, TValue> 本物へ設定する)
    {
        ElementValue<TTarget, TValue> 設定先 = new(設定する先, 本物と等しいか, 本物へ設定する);
        InputValue<TValue> 入力値 = new(初期値, 設定先.Set);
        入力値.Set(初期値);
        return 入力値;
    }
}
