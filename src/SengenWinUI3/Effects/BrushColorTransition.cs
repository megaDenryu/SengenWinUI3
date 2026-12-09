using Microsoft.UI.Xaml.Media;
using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// WinUI には枠線と文字の色の暗黙の動きが無いので、Style の色が替わるとき、部品専用の単色ブラシ(OwnedColorBrush)の色を動かして代わりにする。
// 本物の枠線か文字のブラシを書くのは、この型の Put だけである。単色から単色へ替わるときだけ動き、最初の1回と、グラデーションかアクリルへ替わるとき・それらから替わるときは、動かさず置く(BackgroundTransition と同じ)。
// 時間を決めていなければ、動かさず置く。
// 作るときに、動きを止める片付けを持ち主の寿命へ預ける。
// 前提: UI スレッドで使う。
internal sealed class BrushColorTransition : IBrushWriter
{
    private readonly Action<WinUI.Media.Brush> 本物へ置く;
    private TimeSpan? 時間;
    private WinUI.Media.Brush? 置いたブラシ;
    private OwnedColorBrush? 専用のブラシ;

    internal BrushColorTransition(ILifetimeOwner 持ち主, Action<WinUI.Media.Brush> 本物へ置く)
    {
        this.本物へ置く = 本物へ置く;
        持ち主.Lifetime.OwnDisposable(new CallOnDispose(Stop));
    }

    // 再設定でき、動いている最中の動きは変えず、次に替わるときから新しい時間を使う。
    internal void SetDuration(TimeSpan duration) => 時間 = duration;

    public void Put(WinUI.Media.Brush 新しいブラシ)
    {
        if (時間 is { } 動かす時間 && 新しいブラシ is SolidColorBrush 新しい単色 && 今の表示の色() is { } 始まりの色)
        {
            動かして置く(新しい単色.Color, 始まりの色, 動かす時間);
            return;
        }
        専用のブラシ?.Stop();
        置いたブラシ = 新しいブラシ;
        本物へ置く(新しいブラシ);
    }

    private void Stop() => 専用のブラシ?.Stop();

    // 表示されている色。動いている最中なら途中の色になる。まだ置いていないか、単色でなければ null。
    private Windows.UI.Color? 今の表示の色() => 置いたブラシ is SolidColorBrush 単色 ? 単色.Color : null;

    private void 動かして置く(Windows.UI.Color 終わりの色, Windows.UI.Color 始まりの色, TimeSpan 動かす時間)
    {
        専用のブラシ ??= new OwnedColorBrush();
        // 注意: 始まりの色は、動きを止める前に呼び手が読んである(止めると専用のブラシの色は止める前に書いた値へ戻る)
        SolidColorBrush 動くブラシ = 専用のブラシ.Transition(始まりの色, 終わりの色, 動かす時間);
        置いたブラシ = 動くブラシ;
        本物へ置く(動くブラシ);
    }
}
