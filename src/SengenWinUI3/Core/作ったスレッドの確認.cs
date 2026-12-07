using System.Diagnostics;
using Microsoft.UI.Dispatching;

namespace SengenWinUI3;

// 作ったスレッドの DispatcherQueue を覚え、操作のたびに今のスレッドがそれかを確かめる。違えば例外にせず、部品1つにつき1回だけ Trace の警告にする(部品は画面のスレッドだけで触る約束であり、守られていないことを見つけるための印である)。
// 部品か浮かぶ部品1つにつき、Lifetime が1つだけ持つ。CleanupList と NodeFamily は持たない(どの操作も Lifetime の確かめを通るので、持つと1つの操作で警告が重なる)。
// DispatcherQueue が無いスレッドで作ったときは、確かめる相手が無いので何も確かめない。
internal sealed class 作ったスレッドの確認(string 持ち主の名前)
{
    // 部品を作るたびに WinRT を呼ばないよう、スレッドごとに引いた待ち行列を覚える。無かったときは覚えず、次に作るときに引き直す(後からそのスレッドに待ち行列ができる場合があるため)。
    [ThreadStatic]
    private static DispatcherQueue? このスレッドの待ち行列;

    private readonly DispatcherQueue? 作ったスレッドの待ち行列 = このスレッドの待ち行列 ??= DispatcherQueue.GetForCurrentThread();

    private bool 警告したか;

    // 警告は部品1つにつき1回だけ出す。1つの公開の操作が Lifetime の入口を何度か通る(出来事の登録は ThrowIfDestroyed・ThrowIfWired・OwnDisposable を通る)ので、毎回出すと1つの誤りで警告が重なるためである。
    internal void 今のスレッドを確かめる()
    {
        if (!警告したか && 作ったスレッドの待ち行列 is { HasThreadAccess: false })
        {
            警告したか = true;
            Trace.TraceWarning($"{持ち主の名前} を、作ったスレッドと別のスレッドから操作した。部品は画面のスレッドだけで触る");
        }
    }
}
