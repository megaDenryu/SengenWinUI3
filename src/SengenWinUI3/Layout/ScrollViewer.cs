using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>中身を1つ持ち、収まらない分をスクロールで見せる部品。既定は WinUI 3 と同じく縦にスクロールする。作る関数は <see cref="UI.ScrollViewer(Node, Style?)"/>。</summary>
public sealed class ScrollViewer : Node, IControlNode, IContentOwner
{
    private readonly WinUI.Controls.ScrollViewer 本物 = new();
    private readonly ContentSlot 中身置き場;
    private readonly LightweightResourceTarget 状態ごとの色の書き先;
    private readonly VerticalScroller 縦の位置;

    internal ScrollViewer(Node content)
    {
        中身置き場 = new ContentSlot(this, 中身の本物 => 本物.Content = 中身の本物);
        中身置き場.SetContent(content);
        状態ごとの色の書き先 = LightweightResourceTarget.FromRefreshAfterLoad(本物, LightweightResourceKind.ScrollBar);
        縦の位置 = new VerticalScroller(this, 本物);
    }

    internal override WinUI.FrameworkElement Element => 本物;

    WinUI.Controls.Control IControlNode.Control => 本物;

    /// <summary>中身を入れ替える。前の中身は破棄する。親を持つ部品を渡すと例外を投げる。</summary>
    public ScrollViewer SetContent(Node content)
    {
        ThrowIfDestroyed();
        中身置き場.SetContent(content);
        return this;
    }

    /// <summary>スクロールバーの、畳んでいる間・広げている間・押せない間の色を設定する。読み込まれた後に呼んでもよい。null の項目は書かないので、前に書いた色が残る。</summary>
    public ScrollViewer SetColors(ScrollBarColors colors)
    {
        ThrowIfDestroyed();
        状態ごとの色の書き先.Write(colors, this);
        return this;
    }

    /// <summary>末尾(一番下)までスクロールする。配置をその場でやり直してから動かす。中身を足すたびに呼ぶ欄では <see cref="ScrollToEndAfterLayout"/> を使う。</summary>
    public void ScrollToEnd()
    {
        ThrowIfDestroyed();
        縦の位置.JumpToEnd();
    }

    /// <summary>次の配置が済んだ後に、末尾(一番下)までスクロールする。配置をその場でやり直さないので、中身を足すたびに呼んでよい。配置が済む前に何回呼んでも、スクロールは1回である。</summary>
    public void ScrollToEndAfterLayout()
    {
        ThrowIfDestroyed();
        縦の位置.ScrollToEndAfterLayout();
    }

    /// <summary>先頭(一番上)までスクロールする。隠していた中身を表示した直後に呼んでよい。</summary>
    public void ScrollToTop()
    {
        ThrowIfDestroyed();
        縦の位置.JumpToTop();
    }

    /// <summary>中身の中の部品 <paramref name="child"/> の上端が、見える範囲の上端に来るまでスクロールする。隠していた中身を表示した直後に呼んでよい。中身の外の部品を渡すと例外を投げる。</summary>
    public void ScrollToChild(Node child)
    {
        ThrowIfDestroyed();
        縦の位置.JumpToChild(child.Element);
    }

    /// <summary>末尾にいる間に中身が伸びたら、末尾へ付いていく。利用者が上へスクロールしている間は付いていかない。2回目は例外を投げる。</summary>
    public ScrollViewer StickToEnd()
    {
        ThrowIfDestroyed();
        縦の位置.FollowEnd();
        return this;
    }

    internal override void ApplyStyle(Style style) => ControlStyle.All.Apply(style, 本物, this);

    void IContentOwner.RemoveChildElement(Node child) => 中身置き場.Release(child);
}
