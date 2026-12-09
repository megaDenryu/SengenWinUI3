using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Rectangle の本物の Fill を書く唯一の型。塗りの土台(最後に当てた Style の Fill)と、色の動きを、1つの状態で持つ。
// 色の動きは土台の上に重なり、動いている間は土台を見せない。止めると土台に戻る。Style の Fill を一度も当てていなければ、止めた後は動きのブラシが残る。
// 動いているかは、状態が色が動いているの場合かどうかだけで決まり、動きの本体(OwnedColorBrush)は、その場合だけが持つ。
// Style を当てた時期(動きの前か最中か)で、止めた後の塗りは変わらない。
// 作るときに、動きの片付けを持ち主の寿命へ預ける。
// 前提: UI スレッドで使う。
internal sealed class RectangleFill : IBrushWriter
{
    private readonly WinUI.Shapes.Rectangle 本物;
    private 塗りの状態 状態 = new 土台だけ(null);

    internal RectangleFill(ILifetimeOwner 持ち主, WinUI.Shapes.Rectangle 本物)
    {
        this.本物 = 本物;
        持ち主.Lifetime.OwnDisposable(new CallOnDispose(片付ける));
    }

    void IBrushWriter.Put(WinUI.Media.Brush 新しい土台) => SetBase(新しい土台);

    // 動いている間は土台を覚えるだけにして、本物へ書かない。
    internal void SetBase(WinUI.Media.Brush 新しい土台)
    {
        switch (状態)
        {
            case 土台だけ:
                本物.Fill = 新しい土台;
                状態 = new 土台だけ(新しい土台);
                break;
            case 色が動いている 動いている:
                状態 = new 色が動いている(新しい土台, 動いている.動き);
                break;
        }
    }

    // 前の動きがあれば止めて置き換える。途中経過が1つも無ければ、何も変えずに例外を投げる。
    internal void Animate(TimeSpan duration, ColorKeyFrame[] keyFrames)
    {
        (WinUI.Media.Brush? 土台, OwnedColorBrush 動き) = 状態 switch
        {
            土台だけ 休んでいる => (休んでいる.土台, new OwnedColorBrush()),
            色が動いている 動いている => (動いている.土台, 動いている.動き),
        };
        本物.Fill = 動き.Loop(duration, keyFrames);
        状態 = new 色が動いている(土台, 動き);
    }

    // 動いていなければ何もしない。
    internal void Stop()
    {
        if (状態 is not 色が動いている 動いている)
        {
            return;
        }
        動いている.動き.Dispose();
        状態 = new 土台だけ(動いている.土台);
        if (動いている.土台 is { } 戻す先)
        {
            本物.Fill = 戻す先;
        }
    }

    // 作るときに持ち主の寿命へ預け、破棄のときに呼ばれる(この型を IDisposable にすると、持ち主が CA1001 で IDisposable を求められるため)
    private void 片付ける()
    {
        if (状態 is 色が動いている 動いている)
        {
            動いている.動き.Dispose();
        }
    }

    private sealed record 土台だけ(WinUI.Media.Brush? 土台);
    private sealed record 色が動いている(WinUI.Media.Brush? 土台, OwnedColorBrush 動き);
    private union 塗りの状態(土台だけ, 色が動いている);
}
