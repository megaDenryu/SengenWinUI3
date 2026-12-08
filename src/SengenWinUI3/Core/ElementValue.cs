namespace SengenWinUI3;

// 比べる相手を本物にするので、本物を書く道が複数ある Image に使う。表示する値のコピーは持たない。利用者の入力で値が変わる部品と選ぶ部品は、InputValue が本物の読み方と比べ方を持つ。
// 値を見せるだけの部品は、最後に設定した値と比べる DisplayedValue を使う。
internal sealed class ElementValue<TTarget, TValue>(TTarget 設定する先, Func<TTarget, TValue, bool> 本物と等しいか, Action<TTarget, TValue> 本物へ設定する)
{
    internal void Set(TValue 値)
    {
        if (!本物と等しいか(設定する先, 値))
        {
            本物へ設定する(設定する先, 値);
        }
    }
}
