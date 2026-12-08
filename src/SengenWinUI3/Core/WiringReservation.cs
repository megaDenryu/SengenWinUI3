namespace SengenWinUI3;

// 1回だけの配線の名前を、配線が成功するまで予約する札。Lifetime.ReserveWiring が、2回目でないと確かめてから渡す。
// 配線が成功したら Commit で印を付け、失敗したら Commit を呼ばずに捨てる。印は Commit まで付かないので、本物を置く処理が例外を投げても、同じ名前でもう一度配線できる。
internal readonly struct WiringReservation(EventWiringMarks 印の集まり, string 配線の名前)
{
    // 印を付ける。返した値を Dispose すると印を戻し、同じ名前でまた配線できる(付けた Flyout だけを破棄したときに使う)。
    internal IDisposable Commit()
    {
        印の集まり.Mark(配線の名前);
        return new CallOnDispose(() => 印の集まり.Unmark(配線の名前));
    }
}
