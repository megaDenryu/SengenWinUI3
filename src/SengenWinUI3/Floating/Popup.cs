using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>基準の部品から指定した位置へ、中身を重ねて出す。位置は、基準の左上からのずれ(<c>UI.Popup</c>)か、基準の上(<c>UI.PopupAbove</c>)で指定する。</summary>
public sealed class Popup : FloatingNode
{
    private static readonly Action 何もしない = static () => { };

    private readonly WinUI.Controls.Primitives.Popup 本物 = new();
    private readonly FloatingContent 中身置き場;
    private readonly PopupPlacement 置き方;
    private 基準の待ち 待ち = new 待っていない(); // 基準の読み込みを待つ段階

    internal Popup(Node content, PopupPlacement placement, bool isLightDismissEnabled)
    {
        置き方 = placement;
        本物.IsLightDismissEnabled = isLightDismissEnabled;
        中身置き場 = new(this, 中身 => 本物.Child = 中身);
        中身置き場.SetContent(content);
    }

    /// <summary>初回の基準へ寿命を結び付け、読み込み済みなら開く。未読み込みなら待ち、別の基準なら例外を投げる。</summary>
    public void Open(Node anchor)
    {
        ThrowIfDestroyed();
        anchor.ThrowIfDestroyed();
        AttachOnceTo(anchor, 閉じる);
        待機を解く();
        WinUI.FrameworkElement 基準 = anchor.Element;
        if (基準.IsLoaded)
        {
            開く(基準);
        }
        else
        {
            待ち = new 読み込みを待っている(this.WireRemovableEvent(基準, NodeEvents.Loaded, () => 読み込まれたら開く(基準)));
        }
    }

    /// <summary>待機を取り消して閉じる。基準との寿命の結び付けと中身は保つ。</summary>
    public void Close()
    {
        ThrowIfDestroyed();
        閉じる();
    }

    /// <summary>中身を入れ替え、前の中身を破棄する。</summary>
    public Popup SetContent(Node content)
    {
        ThrowIfDestroyed();
        中身置き場.SetContent(content);
        return this;
    }

    // 中身の破棄は、中身置き場を作ったときの登録で FloatingNode.Destroy が行う。
    // 注意: XamlRoot を空に戻さない。WinUI は一度決めた XamlRoot を変えると COMException(Cannot change XamlRoot when it is already set)を投げ、開いたことのある Popup を持つウインドウを閉じるたびに落ちるためである
    internal override void OnDestroying() => 閉じる();

    private void 開く(WinUI.FrameworkElement 基準)
    {
        WinUI.XamlRoot 根 = 基準.XamlRoot ?? throw new InvalidOperationException("Popup の基準に XamlRoot が無い");
        本物.XamlRoot = 根;
        置き方.ApplyTo(本物, 基準, 根);
        本物.IsOpen = true;
    }

    private void 読み込まれたら開く(WinUI.FrameworkElement 基準)
    {
        待機を解く();
        開く(基準);
    }

    private void 待機を解く()
    {
        Action 待ちを解く = 待ち switch
        {
            待っていない => 何もしない,
            読み込みを待っている 待っている => 待っている.購読.Dispose,
        };
        待ち = new 待っていない(); // 解く処理が例外を投げても、待っている段階を残さない
        待ちを解く();
    }

    private void 閉じる() { 待機を解く(); 本物.IsOpen = false; }

    // 閉じている・基準の読み込みを待っている・開いているの3段階のうち、本物が知らない待つ段階だけを持つ。開いているかは、外側を押して閉じるなど WinUI が自分で変えるので、本物の IsOpen を正本にして写さない。
    private sealed record 待っていない;
    private sealed record 読み込みを待っている(IDisposable 購読);
    private union 基準の待ち(待っていない, 読み込みを待っている);
}
