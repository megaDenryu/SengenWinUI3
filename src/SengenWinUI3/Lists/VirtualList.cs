using System.Collections.ObjectModel;
using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>
/// 見えている行の部品だけを作り、見えなくなった行の部品を別の項目で使い回す一覧。作る関数は <see cref="UI.VirtualList{TItem, TRow}(Func{TRow}, Style?)"/>。
/// スクロールは持たないので、<see cref="ScrollViewer"/> の中に置く(外側のスクロールの見えている範囲で行を作る)。ScrollViewer の外や、高さの決まらない親の中に置くと、行の使い回しが効かず件数ぶんの行を作るので、読み込まれた後に Trace の警告を出す。
/// 行は使い回されて別の項目を見せるので、行の出来事は作るときに1回だけ配線し、ハンドラへは行がいま見せている項目の ID を渡す。
/// 行は <see cref="Component"/> の派生にし、Show で値を設定する。行の作者は Release で項目に結び付いた資源を解く。
/// 行は縦に並べる。<see cref="Style.Spacing"/> を当てると行と行の間隔になる(後から当て直すと替わる)。<see cref="Style.Margin"/> は一覧の外側の余白になる。
/// </summary>
public sealed class VirtualList<TItem, TRow> : Node where TRow : Component, IRecyclableRow<TItem>
{
    private static readonly StyleTarget<WinUI.Controls.ItemsRepeater> 当て方 = new(FrameworkElementStyle.Layout, ItemsRepeaterStyle.行の間隔);

    private readonly WinUI.Controls.ItemsRepeater 本物 = new();
    private readonly RowPool<TItem, TRow> 行の貯め;
    private readonly FixedPlacement 行の置き場;
    private ObservableCollection<渡す項目> 項目List = [];

    internal VirtualList(Func<TRow> createRow)
    {
        行の置き場 = new($"{GetType().Name} の行は一覧が持つ。行だけを Detach か Destroy できない"); // 行は作ってから一覧の破棄まで一覧の子であり、行だけを外す方法は無い
        行の貯め = new(createRow, 行を一覧の子として登録する); // 行の本物は、ItemsRepeater が自分の子へ入れる
        本物.Layout = new WinUI.Controls.StackLayout();
        本物.ItemTemplate = new RowElementFactory(項目を見せる行を用意する, 行を待ちへ入れる);
        本物.ItemsSource = 項目List;
        this.WireEventOfOwnElement<WinUI.FrameworkElement, WinUI.RoutedEventHandler>(本物, NodeEvents.Loaded,
            () => VirtualListPlacement.WarnIfMisplaced(本物, () => IsDestroyed)); // 置き方の誤りは、読み込まれた後の警告で知らせる(例外にしない)
    }

    internal override WinUI.FrameworkElement Element => 本物;

    /// <summary>項目を全部入れ替える。見せていた行は使い回しの待ちへ入る。</summary>
    public VirtualList<TItem, TRow> SetItems(IReadOnlyList<TItem> items)
    {
        ThrowIfDestroyed();
        項目List = new ObservableCollection<渡す項目>(items.Select(static 項目 => new 渡す項目(項目)));
        本物.ItemsSource = 項目List; // 注意: 1件ずつ足すと件数の回だけ ItemsRepeater へ知らせが飛ぶので、項目List 全体を差し替える
        return this;
    }

    /// <summary>末尾へ項目を1つ足す。</summary>
    public VirtualList<TItem, TRow> AddItem(TItem item)
    {
        ThrowIfDestroyed();
        項目List.Add(new 渡す項目(item));
        return this;
    }

    /// <summary><paramref name="index"/> の位置へ項目を差し込む。</summary>
    public VirtualList<TItem, TRow> InsertItem(int index, TItem item)
    {
        ThrowIfDestroyed();
        項目List.Insert(index, new 渡す項目(item));
        return this;
    }

    /// <summary><paramref name="index"/> の項目を置き換える。その項目を見せていた行は、新しい項目を見せ直す。</summary>
    public VirtualList<TItem, TRow> ReplaceItem(int index, TItem item)
    {
        ThrowIfDestroyed();
        項目List[index] = new 渡す項目(item);
        return this;
    }

    /// <summary><paramref name="index"/> の項目を外す。</summary>
    public VirtualList<TItem, TRow> RemoveItemAt(int index)
    {
        ThrowIfDestroyed();
        項目List.RemoveAt(index);
        return this;
    }

    internal override void ApplyStyle(Style style) => 当て方.Apply(style, 本物, this);

    // 子孫(行)の破棄の前に、項目を見せている行を項目から離す。
    internal override void OnDestroying() => 行の貯め.ReleaseAll();

    private void 行を一覧の子として登録する(Node 行) => AdoptChildPlacedElsewhere(行, 行の置き場);

    private WinUI.FrameworkElement 項目を見せる行を用意する(object 項目のデータ)
    {
        ThrowIfDestroyed();
        if (項目のデータ is not 渡す項目 渡す項目の値)
        {
            throw new InvalidOperationException($"{GetType().Name} の ItemsRepeater から、VirtualList に入っていない項目の行を求められた");
        }
        return 行の貯め.Show(渡す項目の値.項目);
    }

    private void 行を待ちへ入れる(WinUI.UIElement 行の本物)
    {
        if (!IsDestroyed)
        {
            行の貯め.Return(行の本物);
        }
    }

    // 項目を WinRT の境目へ渡す箱。項目が構造体でも、境目を値のまま越えずに済ませる(設計の文書の判断9)。
    private sealed class 渡す項目(TItem 項目)
    {
        internal TItem 項目 { get; } = 項目;
    }
}
