using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>画面の木に入れられるものすべての基底。本物の WinUI の部品を1つ持ち、外へは見せない。外からは <see cref="Component"/> だけを継承できる。</summary>
public abstract class Node : IChildOwner, ILifetimeOwner
{
    private readonly NodeFamily 親子関係 = new();
    private readonly Lifetime 寿命;

    private protected Node() => 寿命 = new(GetType().Name);

    internal abstract WinUI.FrameworkElement Element { get; }

    // PulseOpacity が Composition の動きで不透明度を動かしている間の設定。動かしていなければ null。動かしていないときの StopPulse が不透明度を書かないことと、Style の Opacity を当てたときに動きを始め直すことのために持つ。
    internal PulseSetting? Pulse { get; set; }

    /// <summary>後片付けを始めた後は true。利用する側は、UI スレッドへ送った反映の前にもこの値を調べられる。</summary>
    public bool IsDestroyed => 寿命.IsDestroyed;

    /// <summary>今の親から外す。購読は残すので、別の親へ入れ直せる。親が無ければ何もしない。</summary>
    public void Detach()
    {
        ThrowIfDestroyed();
        親子関係.LeaveOwner(this);
    }

    /// <summary>
    /// 自分と子孫の購読を解き、自分の本物を親の本物から外す。2回目は何もしない。
    /// 途中で例外が起きても後片付けを全部済ませてから、起きた例外を <see cref="AggregateException"/> にまとめて投げる。
    /// </summary>
    public void Destroy()
    {
        if (IsDestroyed)
        {
            return;
        }
        親子関係.ThrowIfCannotLeave(this); // 外せない子(一覧の行・Component の根)を破棄しようとすると、親は状態を変えずに例外を投げる
        CollectedExceptions 集めた例外 = new();
        集めた例外.Run(() => 親子関係.LeaveOwner(this)); // 注意: 外すときに自分の本物を読むので、破棄の印を付ける前に外す
        内側を破棄する(集めた例外);
        集めた例外.ThrowIfAny();
    }

    internal void ThrowIfDestroyed() => 寿命.ThrowIfDestroyed();

    // 今、親(別の部品の子)になっているか。Own(Node) が、別の画面の木に入っている部品を預からないために読む。
    internal bool HasParent => 親子関係.HasOwner;

    // 今の親の部品。親が無いか、親が部品でない持ち主(ウインドウ・NodeHost・浮かぶ部品の中身)なら null。添付プロパティの確認が読む。
    internal Node? ParentNode => 親子関係.Owner is Node 親 ? 親 : null;

    // 種類ごとの見た目の当て方。既定は、どの項目も持たない部品として、null でない項目があれば例外を投げる。
    internal virtual void ApplyStyle(Style style) => style.ThrowIfUnsupported(StyleItems.None, this);

    // 種類ごとの後片付け。子孫を破棄する前に呼ばれる。
    internal virtual void OnDestroying() { }

    // 子が自分から離れられるか。外せない子を持つ部品は、状態を変える前に例外を投げるよう上書きする。
    internal virtual void ThrowIfChildCannotLeave(Node child) { }

    // 自分の本物を持ち主の本物へ入れてから、持ち主を覚える。入れるのに失敗したら覚えない。
    internal void BecomeChildOf(IChildOwner owner, Action 本物へ入れる)
    {
        ThrowIfDestroyed();
        親子関係.ThrowIfOwned(this);
        本物へ入れる();
        親子関係.SetOwner(owner);
    }

    // 本物のどこへ入れた子も、これで登録する。入れた後に、子の Grid と Canvas の位置が親に効くかを確かめる。
    internal void AdoptChild(Node child, Action 本物へ入れる)
    {
        登録する(child, 本物へ入れる);
        AttachedPlacementCheck.WarnIfIgnored(this, child);
    }

    // 本物は別の仕組み(親の本物そのもの・ItemsRepeater・見せるときに入れる入れ物)が入れる子を、登録だけする。本物の親はこの部品でないので、位置は確かめない。
    internal void AdoptChildPlacedElsewhere(Node child) => 登録する(child, static () => { });

    // 子孫の本物は1つずつ外さない。子を全部破棄した後に、子の破棄が例外を投げても、本物の子をまとめて外す。
    internal void DestroyAllChildren(Action 本物の子をまとめて外す)
    {
        ThrowIfDestroyed();
        CollectedExceptions 集めた例外 = new();
        子を内側から破棄する(親子関係.TakeChildren(), 集めた例外);
        集めた例外.Run(本物の子をまとめて外す);
        集めた例外.ThrowIfAny();
    }

    internal void OwnDisposable(IDisposable resource) => 寿命.OwnDisposable(resource);

    internal IDisposable OwnRemovable(IDisposable resource) => 寿命.OwnRemovable(resource);

    internal void ThrowIfWired(string eventName) => 寿命.ThrowIfWired(eventName);

    internal void MarkWired(string eventName) => 寿命.MarkWired(eventName);

    internal void UnmarkWired(string eventName) => 寿命.UnmarkWired(eventName);

    Lifetime ILifetimeOwner.Lifetime => 寿命;

    void IChildOwner.AdoptChild(Node child, Action 本物へ入れる) => AdoptChild(child, 本物へ入れる);

    void IChildOwner.ThrowIfCannotRelease(Node child) => ThrowIfChildCannotLeave(child);

    void IChildOwner.ReleaseChild(Node child)
    {
        親子関係.RemoveChild(child); // 注意: 本物から外すのが例外を投げても、破棄した子が子List に残って2回破棄されないよう、先に外す
        if (this is IHasChildren 子を持つ部品)
        {
            子を持つ部品.RemoveChildElement(child);
        }
        else if (this is IContentOwner 中身を持つ部品)
        {
            中身を持つ部品.RemoveChildElement(child);
        }
        else
        {
            throw new InvalidOperationException($"{GetType().Name} は外せる子を持たない");
        }
    }

    private void 登録する(Node child, Action 本物へ入れる)
    {
        ThrowIfDestroyed();
        child.BecomeChildOf(this, 本物へ入れる);
        親子関係.AddChild(child);
    }

    private void 内側を破棄する(CollectedExceptions 集めた例外)
    {
        寿命.Destroy(集めた例外);
        集めた例外.Run(OnDestroying);
        子を内側から破棄する(親子関係.TakeChildren(), 集めた例外);
    }

    private static void 子を内側から破棄する(List<Node>? 破棄する子List, CollectedExceptions 集めた例外)
    {
        foreach (Node 子 in 破棄する子List ?? [])
        {
            子.親子関係.ForgetOwner();
            子.内側を破棄する(集めた例外);
        }
    }
}
