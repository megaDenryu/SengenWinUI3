namespace SengenWinUI3;

// 出来事の引数の Handled を書ける間を、出来事の処理が呼び出し元へ返るまでに限る札。出来事1回につき1つ作る。
// WinUI は、処理が返った後(await の後など)に Handled を書いても無視し、子の既定の処理を起こす。無視されたと分かるよう、返った後に書かれたら Trace の警告を出す。
internal sealed class EventHandledState(bool 最初の値)
{
    private bool 処理済みか = 最初の値;
    private bool 処理が返ったか;

    internal bool Handled => 処理済みか;

    internal void Set(bool 値, string 入力の型の名前)
    {
        if (処理が返ったか)
        {
            System.Diagnostics.Trace.TraceWarning($"{入力の型の名前}.Handled は、出来事の処理が返った後に書いても効かないので無視する。処理済みにするなら、await の前の同期の部分で書く");
            return;
        }
        処理済みか = 値;
    }

    // 処理が返った後に呼び、最終的な値を返す。呼び出し元が引数の Handled へ書き、以後の Set は警告になる。
    internal bool Complete()
    {
        処理が返ったか = true;
        return 処理済みか;
    }
}
