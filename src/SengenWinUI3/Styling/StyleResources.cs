using System.Runtime.CompilerServices;
using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Style が持つ、初めて当てるときに作るブラシとフォント。Style は値と印だけを持ち、WinUI の資源はこの型が持つ。With が返す Style は新しいこの型を持ち、前の Style と資源を共有しない。
// 注意: WinUI のブラシとフォントは作ったスレッドに結び付くので、資源は作ったスレッドごとに分けて持つ。同じ Style を当てた部品のうち、同じスレッドの部品だけが同じブラシを共有する。別のスレッドの部品へ当てると、そのスレッドで新しく作る。
internal sealed class StyleResources
{
    // スレッドが終わったら、そのスレッドの資源も解ける。
    private readonly ConditionalWeakTable<Thread, スレッドの資源> スレッドごとの資源 = new();

    internal WinUI.Media.Brush? Background(Brush? 塗り) => 塗り is { } 値 ? 今のスレッドの資源().背景のブラシ ??= 値.ToWinUI() : null;

    internal WinUI.Media.Brush? Foreground(Brush? 塗り) => 塗り is { } 値 ? 今のスレッドの資源().文字のブラシ ??= 値.ToWinUI() : null;

    internal WinUI.Media.Brush? BorderBrush(Brush? 塗り) => 塗り is { } 値 ? 今のスレッドの資源().枠線のブラシ ??= 値.ToWinUI() : null;

    internal WinUI.Media.Brush? Fill(Brush? 塗り) => 塗り is { } 値 ? 今のスレッドの資源().図形のブラシ ??= 値.ToWinUI() : null;

    internal WinUI.Media.Brush? Stroke(Brush? 塗り) => 塗り is { } 値 ? 今のスレッドの資源().輪郭のブラシ ??= 値.ToWinUI() : null;

    internal WinUI.Media.FontFamily? FontFamily(string? 名前) => 名前 is { } 値 ? 今のスレッドの資源().フォント ??= new WinUI.Media.FontFamily(値) : null;

    private スレッドの資源 今のスレッドの資源() => スレッドごとの資源.GetValue(Thread.CurrentThread, static _ => new スレッドの資源());

    // 1つのスレッドだけが読み書きするので、鍵を掛けない。
    private sealed class スレッドの資源
    {
        internal WinUI.Media.Brush? 背景のブラシ;
        internal WinUI.Media.Brush? 文字のブラシ;
        internal WinUI.Media.Brush? 枠線のブラシ;
        internal WinUI.Media.Brush? 図形のブラシ;
        internal WinUI.Media.Brush? 輪郭のブラシ;
        internal WinUI.Media.FontFamily? フォント;
    }
}
