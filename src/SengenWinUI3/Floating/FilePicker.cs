using WinUI = Microsoft.UI.Xaml;
using Pickers = Microsoft.Windows.Storage.Pickers;

namespace SengenWinUI3;

/// <summary>基準の部品のウインドウを持ち主にして、ファイルを1つ選ばせる OS の画面を出す。</summary>
public static class FilePicker
{
    /// <summary>
    /// 基準の部品のウインドウを持ち主にして、ファイルを1つ選ばせる。
    /// <paramref name="extensions"/> は選べるファイルの拡張子(例: ".exe")で、空なら全部のファイルから選べる。
    /// 基準が画面に載っていなければ例外にする。画面を開けない環境の失敗は <see cref="FilePickFailed"/> で返す。
    /// </summary>
    public static async Task<FilePickResult> PickFileAsync(Node anchor, IReadOnlyList<string> extensions)
    {
        anchor.ThrowIfDestroyed();
        WinUI.XamlRoot 根 = anchor.Element.XamlRoot ?? throw new InvalidOperationException("FilePicker の基準に XamlRoot が無い");
        Microsoft.UI.WindowId? 持ち主 = 根.ContentIslandEnvironment?.AppWindowId;
        if (持ち主 is not { } 持ち主のウインドウ)
        {
            return new FilePickFailed("基準の部品のウインドウを特定できない");
        }
        try
        {
            Pickers.FileOpenPicker 選ぶ画面 = new(持ち主のウインドウ);
            foreach (string 拡張子 in extensions)
            {
                選ぶ画面.FileTypeFilter.Add(拡張子);
            }
            if (extensions.Count == 0)
            {
                選ぶ画面.FileTypeFilter.Add("*");
            }
            Pickers.PickFileResult? 結果 = await 選ぶ画面.PickSingleFileAsync();
            if (結果 is null)
            {
                return new FilePickCancelled();
            }
            return new PickedFile(new FileInfo(結果.Path));
        }
        catch (OperationCanceledException)
        {
            return new FilePickCancelled();
        }
        catch (Exception 例外) when (例外 is System.Runtime.InteropServices.COMException or InvalidOperationException or ArgumentException or IOException or NotSupportedException or UnauthorizedAccessException)
        {
            return new FilePickFailed(例外.Message);
        }
    }
}
