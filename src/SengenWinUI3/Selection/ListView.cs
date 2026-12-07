using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>1つを選ぶ一覧。項目の使い回しは持たない。選択肢は「値と部品の組」で受け、選択の設定と通知は値で扱う。位置は外へ出さない。ItemsSource は持たない。</summary>
public sealed class ListView<TValue> : Node, IContentOwner, IControlNode where TValue : notnull
{
    private static readonly EventBinding<WinUI.Controls.ListView, WinUI.Controls.SelectionChangedEventHandler, EventArgs> 選択の出来事 = new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(EventArgs.Empty),
        static (本物, ハンドラ) => 本物.SelectionChanged += ハンドラ,
        static (本物, ハンドラ) => 本物.SelectionChanged -= ハンドラ);

    private readonly WinUI.Controls.ListView 本物 = new() { SelectionMode = WinUI.Controls.ListViewSelectionMode.Single };
    private readonly SelectionChoices<TValue> 選択肢;

    internal ListView(IEqualityComparer<TValue>? valueComparer) =>
        選択肢 = SelectionChoices<TValue>.For(本物, 本物.Items, static 本物 => 本物.SelectedIndex, static (本物, 位置) => 本物.SelectedIndex = 位置, valueComparer);

    internal override WinUI.FrameworkElement Element => 本物;
    WinUI.Controls.Control IControlNode.Control => 本物;
    void IContentOwner.RemoveChildElement(Node child) => 選択肢.Remove(child);

    /// <summary>選択肢を末尾へ足す。親を持つ部品を渡すと例外を投げる。値が重なると、値で選ぶときは先の選択肢が選ばれ、Trace の警告を出す。</summary>
    public ListView<TValue> AddChoice(TValue value, Node content)
    {
        ThrowIfDestroyed();
        return InsertChoice(選択肢.Count, value, content);
    }

    /// <summary>選択肢を <paramref name="index"/> の位置へ差し込む。選択は、差し込む前に選んでいた値のままである。</summary>
    public ListView<TValue> InsertChoice(int index, TValue value, Node content)
    {
        ThrowIfDestroyed();
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, 選択肢.Count);
        AdoptChild(content, () => 選択肢.Insert(index, value, content));
        return this;
    }

    /// <summary>選択肢を全部破棄する。</summary>
    public ListView<TValue> DestroyChoices()
    {
        DestroyAllChildren(選択肢.Clear);
        return this;
    }

    /// <summary>値の選択肢を選ぶ。無い値は選択を変えず、Trace の警告を出す。この設定による変更は通知しない。</summary>
    public ListView<TValue> SetSelected(TValue value)
    {
        ThrowIfDestroyed();
        選択肢.Select(value);
        return this;
    }

    /// <summary>未選択にする。この設定による変更は通知しない。</summary>
    public ListView<TValue> ClearSelection()
    {
        ThrowIfDestroyed();
        選択肢.ClearSelection();
        return this;
    }

    /// <summary>利用者が選んだ値を通知する。選択肢の操作中と、設定した値への変更は通知しない。2回目の登録は例外になる。</summary>
    public ListView<TValue> OnSelectionChanged(Action<TValue> handler) =>
        this.WireEvent(nameof(OnSelectionChanged), 本物, 選択の出来事, () => 選択肢.NotifyUserChange(handler));

    internal override void ApplyStyle(Style style) => ControlStyle.All.Apply(style, 本物, this);
}
