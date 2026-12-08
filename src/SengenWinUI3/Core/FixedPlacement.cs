namespace SengenWinUI3;

// 子だけを外す方法が無い置き場。Component の根(根の本物は Component の本物そのもの)と、VirtualList の行(行は一覧の破棄まで一覧の子)が使う。
internal sealed class FixedPlacement(string 外せない理由) : IChildPlacement
{
    public void ThrowIfCannotRemove(Node child) => throw new InvalidOperationException(外せない理由);

    // 前提: 子が離れる前に必ず ThrowIfCannotRemove が呼ばれて例外になるので、ここへは来ない。
    public void RemoveElement(Node child) => ThrowIfCannotRemove(child);
}
