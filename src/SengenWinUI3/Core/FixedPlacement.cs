namespace SengenWinUI3;

// 子だけを外す方法が無い置き場。Component の根(根の本物は Component の本物そのもの)が使う。外せない理由の文は、外そうとしたときにだけ組み立てる。
internal sealed class FixedPlacement(Type 部品の型) : IChildPlacement
{
    public void ThrowIfCannotRemove(Node child) => throw new InvalidOperationException($"{部品の型.Name} の根は外せない。根の本物は {部品の型.Name} の本物そのものである");

    // 前提: 子が離れる前に必ず ThrowIfCannotRemove が呼ばれて例外になるので、ここへは来ない。
    public void RemoveElement(Node child) => ThrowIfCannotRemove(child);
}
