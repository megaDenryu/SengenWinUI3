using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 選ぶ3部品(ComboBox・ListView・RadioButtons)の公開の操作の中身。選択肢を「値と部品の組」で入れる・差し込む・全部破棄する・値で選ぶ・未選択へ戻す・利用者の選択を通知する。
// 持ち主の部品を通して子を登録するので、子の覚えと破棄は基底の Node が持つ。値と位置の対応は SelectionChoices が持つ。
// 3部品は WinUI の部品の作り方と選ぶ口(IChoiceControl)の選び方だけを書き、公開の操作は1行でこの型へ渡す。
internal sealed class ChoiceList<TValue> where TValue : notnull
{
    private static readonly EventBinding<IChoiceControl, WinUI.Controls.SelectionChangedEventHandler, EventArgs> 選択の出来事 = new(
        static (口, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(EventArgs.Empty),
        static (口, ハンドラ) => 口.SubscribeSelectionChanged(ハンドラ),
        static (口, ハンドラ) => 口.UnsubscribeSelectionChanged(ハンドラ));

    private readonly Node 持ち主;
    private readonly IChoiceControl 口;
    private readonly SelectionChoices<TValue> 選択肢;

    internal ChoiceList(Node owner, IChoiceControl choiceControl, IEqualityComparer<TValue>? valueComparer)
    {
        持ち主 = owner;
        口 = choiceControl;
        選択肢 = new(choiceControl, valueComparer);
    }

    internal void Add(TValue value, Node content)
    {
        持ち主.ThrowIfDestroyed();
        Insert(選択肢.Count, value, content);
    }

    internal void Insert(int index, TValue value, Node content)
    {
        持ち主.ThrowIfDestroyed();
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, 選択肢.Count);
        持ち主.AdoptChild(content, () => 選択肢.Insert(index, value, content));
    }

    internal void DestroyAll() => 持ち主.DestroyAllChildren(選択肢.Clear);

    // 子が Detach か Destroy で離れるとき、持ち主から呼ばれる。
    internal void Remove(Node content) => 選択肢.Remove(content);

    internal void Select(TValue value)
    {
        持ち主.ThrowIfDestroyed();
        選択肢.Select(value);
    }

    internal void ClearSelection()
    {
        持ち主.ThrowIfDestroyed();
        選択肢.ClearSelection();
    }

    internal void OnSelectionChanged(Action<TValue> handler) =>
        持ち主.WireEvent(nameof(OnSelectionChanged), 口, 選択の出来事, () => 選択肢.NotifyUserChange(handler));
}
