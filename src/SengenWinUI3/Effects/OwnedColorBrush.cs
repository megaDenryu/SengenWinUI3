using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 部品専用の、色が動く単色ブラシ。Style が持つブラシは同じ Style を当てた部品で共有されるので、そのブラシの色は動かさない。動かす色はこの専用のブラシが持つ。
// 専用のブラシの色を Storyboard で動かす手順(対象を専用のブラシの Color へ向け、始め、本物へ置くブラシを返す)を、枠線と文字の色の遷移(BrushColorTransition)と、塗りの色の繰り返し(RectangleFill)で共有する。
// 本物へ置くのは持ち主である。返したブラシは、動きの間、いつも同じ専用のブラシである。
// 止めると色は、動かす前に書いた値(Transition なら始まりの色、Loop なら最初の途中経過の色)へ戻る。
// 前提: UI スレッドで使う。
internal sealed class OwnedColorBrush : IDisposable
{
    private readonly SolidColorBrush ブラシ = new();
    private Storyboard? 動き;

    // 前の動きを止め、始まりの色から終わりの色まで1回動かして、本物へ置くブラシを返す。
    internal SolidColorBrush Transition(Windows.UI.Color 始まりの色, Windows.UI.Color 終わりの色, TimeSpan 時間)
    {
        ColorAnimation 色の動き = new() { From = 始まりの色, To = 終わりの色, Duration = new WinUI.Duration(時間) };
        return 動かす(始まりの色, 色の動き);
    }

    // 前の動きを止め、途中経過を直線でつないだ動きを止めるまで繰り返して、本物へ置くブラシを返す。途中経過が1つも無ければ、何も変えずに例外を投げる。
    internal SolidColorBrush Loop(TimeSpan 一周の長さ, ColorKeyFrame[] 途中経過List)
    {
        if (途中経過List.Length == 0)
        {
            throw new ArgumentException("途中経過は1つ以上要る", nameof(途中経過List));
        }
        ColorAnimationUsingKeyFrames 色の動き = new() { Duration = new WinUI.Duration(一周の長さ), RepeatBehavior = RepeatBehavior.Forever };
        foreach (ColorKeyFrame 途中経過 in 途中経過List)
        {
            色の動き.KeyFrames.Add(new LinearColorKeyFrame { KeyTime = KeyTime.FromTimeSpan(途中経過.KeyTime), Value = 途中経過.Value.ToWinUI() });
        }
        return 動かす(途中経過List[0].Value.ToWinUI(), 色の動き);
    }

    internal void Stop() => 動き?.Stop();

    public void Dispose() => Stop();

    private SolidColorBrush 動かす(Windows.UI.Color 止めたときに戻る色, Timeline 色の動き)
    {
        動き?.Stop(); // 注意: 止めると専用のブラシの色は止める前に書いた値へ戻るので、戻る色は止めた後に書く
        ブラシ.Color = 止めたときに戻る色;
        Storyboard.SetTarget(色の動き, ブラシ);
        Storyboard.SetTargetProperty(色の動き, "Color");
        動き = new Storyboard();
        動き.Children.Add(色の動き);
        動き.Begin();
        return ブラシ;
    }
}
