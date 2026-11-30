namespace SengenWinUI3;

// 比べる相手を本物にするので、利用者の入力で値が変わる部品(InputValue が包む)と選ぶ部品と、本物を書く道が複数ある Image に使う。表示する値のコピーは持たない。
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
