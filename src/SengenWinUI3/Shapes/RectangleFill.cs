using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Rectangle の本物の Fill を書く唯一の型。塗りの土台(最後に当てた Style の Fill)と、色の動きのブラシを区別する。
// 色の動きは土台の上に重なり、動いている間は土台を見せない。止めると土台に戻る。Style の Fill を一度も当てていなければ、止めた後は動きのブラシが残る。
// Style を当てた時期(動きの前か最中か)で、止めた後の塗りは変わらない。
// 前提: UI スレッドで使う。
internal sealed class RectangleFill(WinUI.Shapes.Rectangle 本物)
{
    private WinUI.Media.Brush? 土台;
    private bool 動いているか;

    // 動いている間は土台を覚えるだけにして、本物へ書かない。
    internal void SetBase(WinUI.Media.Brush 新しい土台)
    {
        土台 = 新しい土台;
        if (!動いているか)
        {
            本物.Fill = 新しい土台;
        }
    }

    internal void Animate(WinUI.Media.Brush 動きのブラシ)
    {
        動いているか = true;
        本物.Fill = 動きのブラシ;
    }

    // 動いていなければ何もしない。
    internal void ReturnToBase()
    {
        if (!動いているか)
        {
            return;
        }
        動いているか = false;
        if (土台 is { } 戻す先)
        {
            本物.Fill = 戻す先;
        }
    }
}
