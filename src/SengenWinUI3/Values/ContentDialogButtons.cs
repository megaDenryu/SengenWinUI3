using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>確認の画面の3つのボタン(主・2つ目・閉じる)の表示。3つとも名前を付けて指定するので、順序を取り違えない。</summary>
public sealed class ContentDialogButtons
{
    /// <summary>主の操作のボタン。</summary>
    public required ContentDialogButton Primary { get; init; }

    /// <summary>2つ目の操作のボタン。</summary>
    public required ContentDialogButton Secondary { get; init; }

    /// <summary>閉じるボタン。</summary>
    public required ContentDialogButton Close { get; init; }

    // 3つの文字を本物へ書く。3つとも隠すと、利用者がボタンで閉じられない確認の画面になるので、警告にする。
    internal void WriteTo(WinUI.Controls.ContentDialog 本物)
    {
        本物.PrimaryButtonText = Primary.ToWinUI();
        本物.SecondaryButtonText = Secondary.ToWinUI();
        本物.CloseButtonText = Close.ToWinUI();
        if (AllHidden)
        {
            System.Diagnostics.Trace.TraceWarning("ContentDialog のボタンが3つとも隠してある。利用者がボタンで閉じられない。少なくとも1つを表示する");
        }
    }

    // 既定のボタンを本物へ書く。隠したボタンを既定にしても、WinUI は黙って無視し、Enter が効かないので、警告にする。None は既定を決めないので、隠したボタンに当たらない。
    internal void WriteDefault(ContentDialogDefaultButton defaultButton, WinUI.Controls.ContentDialog 本物)
    {
        (bool 隠してある, WinUI.Controls.ContentDialogButton 本物の値) = defaultButton switch
        {
            ContentDialogDefaultButton.None => (false, WinUI.Controls.ContentDialogButton.None),
            ContentDialogDefaultButton.Primary => (Primary.IsHidden, WinUI.Controls.ContentDialogButton.Primary),
            ContentDialogDefaultButton.Secondary => (Secondary.IsHidden, WinUI.Controls.ContentDialogButton.Secondary),
            ContentDialogDefaultButton.Close => (Close.IsHidden, WinUI.Controls.ContentDialogButton.Close),
            _ => throw new ArgumentOutOfRangeException(nameof(defaultButton), defaultButton, null),
        };
        if (隠してある)
        {
            System.Diagnostics.Trace.TraceWarning($"ContentDialog の既定のボタン({defaultButton})が隠してある。WinUI は隠したボタンを既定にせず、Enter が効かない。表示するボタンを既定にする");
        }
        本物.DefaultButton = 本物の値;
    }

    private bool AllHidden => Primary.IsHidden && Secondary.IsHidden && Close.IsHidden;
}
