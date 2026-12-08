using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// WinUI には枠線と文字の色の暗黙の動きが無いので、Style の色が替わるとき、部品専用の SolidColorBrush の色を Storyboard で動かして代わりにする。
// Style が持つブラシは同じ Style を当てた部品で共有されるので、そのブラシの色は動かさない。動かす色は部品専用のブラシが持つ。
// 本物の枠線か文字のブラシを書くのは、この型の Put だけである。単色から単色へ替わるときだけ動き、最初の1回と、グラデーションかアクリルへ替わるとき・それらから替わるときは、動かさず置く(BackgroundTransition と同じ)。
// 時間を決めていなければ、動かさず置く。
// 前提: UI スレッドで使う。
internal sealed class BrushColorTransition(Action<WinUI.Media.Brush> 本物へ置く) : IBrushWriter
{
    private TimeSpan? 時間;
    private WinUI.Media.Brush? 置いたブラシ;
    private SolidColorBrush? 専用のブラシ;
    private Storyboard? 動き;

    // 再設定でき、動いている最中の動きは変えず、次に替わるときから新しい時間を使う。
    internal void SetDuration(TimeSpan duration) => 時間 = duration;

    public void Put(WinUI.Media.Brush 新しいブラシ)
    {
        if (時間 is { } 動かす時間 && 新しいブラシ is SolidColorBrush 新しい単色 && 今の表示の色() is { } 始まりの色)
        {
            動かして置く(新しい単色.Color, 始まりの色, 動かす時間);
            return;
        }
        動き?.Stop();
        置いたブラシ = 新しいブラシ;
        本物へ置く(新しいブラシ);
    }

    internal void Stop() => 動き?.Stop();

    // 表示されている色。動いている最中なら途中の色になる。まだ置いていないか、単色でなければ null。
    private Windows.UI.Color? 今の表示の色() => 置いたブラシ is SolidColorBrush 単色 ? 単色.Color : null;

    private void 動かして置く(Windows.UI.Color 終わりの色, Windows.UI.Color 始まりの色, TimeSpan 動かす時間)
    {
        動き?.Stop(); // 注意: 止めると専用のブラシの色は止める前に書いた値へ戻るので、始まりの色は止める前に読んである
        専用のブラシ ??= new SolidColorBrush();
        専用のブラシ.Color = 始まりの色;
        ColorAnimation 色の動き = new() { From = 始まりの色, To = 終わりの色, Duration = new WinUI.Duration(動かす時間) };
        Storyboard.SetTarget(色の動き, 専用のブラシ);
        Storyboard.SetTargetProperty(色の動き, "Color");
        動き = new Storyboard();
        動き.Children.Add(色の動き);
        置いたブラシ = 専用のブラシ;
        本物へ置く(専用のブラシ);
        動き.Begin();
    }
}
