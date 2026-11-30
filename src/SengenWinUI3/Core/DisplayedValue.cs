namespace SengenWinUI3;

// 値を見せるだけの部品のための型。利用者の入力で本物の値が変わらず、本物を書くのが SengenWinUI3 だけの部品が使う。
// 比べる相手は本物でなく最後に設定した値なので、設定のたびに本物を読まない。利用者の入力で値が変わる部品と選ぶ部品は ElementValue を使う。
// 注意: 本物へ設定する道は、この型の Set だけにする。ほかの道が本物を書くと、最後に設定した値と本物がずれる。
internal sealed class DisplayedValue<TTarget, TValue>
{
    private readonly TTarget 設定する先;
    private readonly Action<TTarget, TValue> 本物へ設定する;
    private TValue 最後に設定した値;

    // 初期値は必ず本物へ書く。設定が例外なら、この型を作れない。
    internal DisplayedValue(TTarget 設定する先, TValue 初期値, Action<TTarget, TValue> 本物へ設定する)
    {
        this.設定する先 = 設定する先;
        this.本物へ設定する = 本物へ設定する;
        本物へ設定する(設定する先, 初期値);
        最後に設定した値 = 初期値;
    }

    // 最後に設定した値と等しければ、本物へ書かない。設定が例外なら、最後に設定した値を更新しない。
    internal void Set(TValue 値)
    {
        if (EqualityComparer<TValue>.Default.Equals(最後に設定した値, 値))
        {
            return;
        }
        本物へ設定する(設定する先, 値);
        最後に設定した値 = 値;
    }
}
