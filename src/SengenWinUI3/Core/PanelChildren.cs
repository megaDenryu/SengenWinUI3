using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 子を何個でも持つ部品(StackPanel・Canvas・Grid・LayoutPanel)の、Panel の Children への置き場。本物の子は登録した子だけにし、全部外すときもその本物だけを外す。
internal sealed class PanelChildren(WinUI.Controls.UIElementCollection 本物の子) : IChildPlacement
{
    internal int Count => 本物の子.Count;

    internal ChildInsertion ToInsertion(int index, Node child) => new(this, () => 本物の子.Insert(index, child.Element));

    internal void Clear() => 本物の子.Clear();

    public void RemoveElement(Node child) => _ = 本物の子.Remove(child.Element);
}
