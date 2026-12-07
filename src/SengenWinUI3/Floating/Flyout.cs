using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>部品の近くに重ねて出す小さな画面。押せる部品へ <c>.Flyout(flyout)</c> で付け、押したら開く。作る関数は <see cref="UI.Flyout(Node)"/>。</summary>
public sealed class Flyout : FloatingNode, IFlyoutNode
{
    private readonly WinUI.Controls.Flyout 本物 = new();

    internal Flyout(Node content)
    {
        FloatingContent 中身置き場 = new(this, 中身の本物 => 本物.Content = 中身の本物); // 作ると破棄の登録を兼ねるので、Flyout は置き場を持ち続けない
        中身置き場.SetContent(content);
    }

    WinUI.Controls.Primitives.FlyoutBase IFlyoutNode.FlyoutElement => 本物;

    /// <summary>開いていれば閉じる。</summary>
    public void Hide()
    {
        ThrowIfDestroyed();
        本物.Hide();
    }

    // 中身の破棄は、中身置き場を作ったときの登録で FloatingNode.Destroy が行う。
    internal override void OnDestroying() => 本物.Hide();
}
