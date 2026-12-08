namespace SengenWinUI3;

// 1回だけの配線の名前を、配線が成功するまで予約する札。Lifetime.ReserveWiring が、2回目でないと確かめてから渡す。
// 配線が成功したら Commit か CommitUndoable で印を付け、失敗したら呼ばずに捨てる。印は1回しか付かず、2回目の呼びは何もしない。
// class にするのは、default で作った札が名前も台帳も持たずに Commit で落ちる値を作れないようにするためである。
internal sealed class WiringReservation(EventWiringMarks 印の台帳, string 配線の名前)
{
    private bool 印を付けたか;

    // 印だけを付ける。印を戻す必要が無い配線(部品の破棄まで残る購読)が呼ぶ。
    internal void Commit() => 印を付ける();

    // 印を付け、印を戻す札を返す。返した札を Dispose すると印を戻し、2回目の Dispose は何もしない(同じ名前で付け直した別の印を戻さない)。
    // 既に印を付けた札へ呼ぶと、何も戻さない札を返す。
    internal IDisposable CommitUndoable() => 印を付ける() ? new 印を戻す札(印の台帳, 配線の名前) : 戻すものが無い札;

    private bool 印を付ける()
    {
        if (印を付けたか)
        {
            return false;
        }
        印を付けたか = true;
        印の台帳.Mark(配線の名前);
        return true;
    }

    private static readonly IDisposable 戻すものが無い札 = new CallOnDispose(static () => { });

    private sealed class 印を戻す札(EventWiringMarks 印の台帳, string 配線の名前) : IDisposable
    {
        private bool 戻したか;

        public void Dispose()
        {
            if (戻したか)
            {
                return;
            }
            戻したか = true;
            印の台帳.Unmark(配線の名前);
        }
    }
}
