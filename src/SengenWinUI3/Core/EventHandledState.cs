namespace SengenWinUI3;

// 出来事の引数の Handled を書ける間を、出来事の処理が呼び出し元へ返るまでに限る札。出来事1回につき1つ作る。
// WinUI は、処理が返った後(await の後など)に Handled を書いても無視し、子の既定の処理を起こす。無視されたと分かるよう、返った後に書かれたら Trace の警告を出す。
// 札は Lend だけが作り、処理が返ったら(例外でも)最終的な値を引数へ書き戻して閉じる。呼び手が閉じ忘れる道は無い。
// 開始と終了をメソッドで呼ばせるセッション型(using と Dispose)にしなかったのは、using の書き忘れを型で止められないためである。
internal sealed class EventHandledState
{
    private bool 処理済みか;
    private bool 処理が返ったか;

    private EventHandledState(bool 最初の値) => 処理済みか = 最初の値;

    internal bool Handled => 処理済みか;

    // 札を作って処理へ貸し、処理が返ったら、処理が例外を投げても、最終的な値を出来事の引数へ書く。以後の Set は警告になる。
    internal static void Lend<TDispatch>(TDispatch 呼び出し) where TDispatch : struct, IHandledDispatch
    {
        EventHandledState 札 = new(呼び出し.Handled);
        try
        {
            呼び出し.Invoke(札);
        }
        finally
        {
            呼び出し.Handled = 札.Complete();
        }
    }

    internal void Set(bool 値, string 入力の型の名前)
    {
        if (処理が返ったか)
        {
            System.Diagnostics.Trace.TraceWarning($"{入力の型の名前}.Handled は、出来事の処理が返った後に書いても効かないので無視する。処理済みにするなら、await の前の同期の部分で書く");
            return;
        }
        処理済みか = 値;
    }

    private bool Complete()
    {
        処理が返ったか = true;
        return 処理済みか;
    }
}
