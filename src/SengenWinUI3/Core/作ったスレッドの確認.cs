using System.Diagnostics;
using Microsoft.UI.Dispatching;

namespace SengenWinUI3;

// 作ったスレッドの DispatcherQueue を覚え、操作のたびに今のスレッドがそれかを確かめる。違えば例外にせず Trace の警告にする(部品は画面のスレッドだけで触る約束であり、守られていないことを見つけるための印である)。
// DispatcherQueue が無いスレッドで作ったときは、確かめる相手が無いので何も確かめない。
internal sealed class 作ったスレッドの確認(string 持ち主の名前)
{
    private readonly DispatcherQueue? 作ったスレッドの待ち行列 = DispatcherQueue.GetForCurrentThread();

    internal void 今のスレッドを確かめる()
    {
        if (作ったスレッドの待ち行列 is { HasThreadAccess: false })
        {
            Trace.TraceWarning($"{持ち主の名前} を、作ったスレッドと別のスレッドから操作した。部品は画面のスレッドだけで触る");
        }
    }
}
