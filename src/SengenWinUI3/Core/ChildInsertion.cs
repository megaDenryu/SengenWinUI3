namespace SengenWinUI3;

// 子の本物を持ち主の本物へ入れる処理と、入れた先の置き場の組。置き場が自分の入れ方として作る(各置き場の ToInsertion)ので、
// 呼び手は置き場と入れる処理を別々に渡さず、別の親の置き場を取り違えて渡せない。
internal sealed class ChildInsertion
{
    private readonly Action 本物へ入れる;

    // 前提: placement には、入れる処理を作った置き場自身(this)を渡す。
    internal ChildInsertion(IChildPlacement placement, Action 本物へ入れる)
    {
        Placement = placement;
        this.本物へ入れる = 本物へ入れる;
    }

    internal IChildPlacement Placement { get; }

    internal void InsertElement() => 本物へ入れる();
}
