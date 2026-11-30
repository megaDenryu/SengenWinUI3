using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Style が持つ、初めて当てるときに作るブラシとフォント。Style は値と印だけを持ち、WinUI の資源はこの型が持つ。With が返す Style は新しいこの型を持ち、前の Style と資源を共有しない。
// 注意: ブラシは初めて当てるときに作り、同じ Style を当てた部品で共有する。WinUI のブラシは作ったスレッドに結び付くので、1つの Style は1つの UI スレッドの部品にだけ当てる。
internal sealed class StyleResources
{
    private WinUI.Media.Brush? 背景のブラシ;
    private WinUI.Media.Brush? 文字のブラシ;
    private WinUI.Media.Brush? 枠線のブラシ;
    private WinUI.Media.Brush? 図形のブラシ;
    private WinUI.Media.Brush? 輪郭のブラシ;
    private WinUI.Media.FontFamily? フォント;

    internal WinUI.Media.Brush? Background(Brush? 塗り) => 塗り is { } 値 ? 背景のブラシ ??= 値.ToWinUI() : null;

    internal WinUI.Media.Brush? Foreground(Brush? 塗り) => 塗り is { } 値 ? 文字のブラシ ??= 値.ToWinUI() : null;

    internal WinUI.Media.Brush? BorderBrush(Brush? 塗り) => 塗り is { } 値 ? 枠線のブラシ ??= 値.ToWinUI() : null;

    internal WinUI.Media.Brush? Fill(Brush? 塗り) => 塗り is { } 値 ? 図形のブラシ ??= 値.ToWinUI() : null;

    internal WinUI.Media.Brush? Stroke(Brush? 塗り) => 塗り is { } 値 ? 輪郭のブラシ ??= 値.ToWinUI() : null;

    internal WinUI.Media.FontFamily? FontFamily(string? 名前) => 名前 is { } 値 ? フォント ??= new WinUI.Media.FontFamily(値) : null;
}
