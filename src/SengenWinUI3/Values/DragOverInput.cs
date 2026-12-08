using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>
/// ドラッグされているデータが部品の上にあるあいだの出来事の中身。出来事のたびに割り当てないよう構造体にした。
/// 受け入れる操作は処理の戻り値で返すので、データを待たせる札(<see cref="DragInput.GetDeferral"/>)と非同期の読み取りは持たない。それらはドロップの出来事の <see cref="DragInput"/> だけが持つ。
/// </summary>
public readonly struct DragOverInput
{
    private readonly WinUI.DragEventArgs 元の出来事;

    internal DragOverInput(WinUI.DragEventArgs 元の出来事) => this.元の出来事 = 元の出来事;

    /// <summary>ドラッグされているデータに、ファイルかフォルダ(WinUI の StorageItems)が入っているか。</summary>
    public bool ContainsStorageItems => 元の出来事.DataView.Contains(Windows.ApplicationModel.DataTransfer.StandardDataFormats.StorageItems);
}
