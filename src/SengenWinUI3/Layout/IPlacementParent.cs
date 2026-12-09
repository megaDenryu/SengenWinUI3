namespace SengenWinUI3;

// 子の位置(WinUI の添付プロパティ)を読む親。読む位置の種類と、その種類の位置が定義の外を指していないかの確かめを、親が自分で持つ。
// 実装は Grid と Canvas である。位置を読まない親は実装しない。AttachedPlacementCheck は、この目印を持つ親の種類と、PlacementParentKind の全部を比べて、無視される位置を知らせる。
internal interface IPlacementParent
{
    PlacementParentKind ReadsPlacement { get; }

    void WarnIfOutside(Microsoft.UI.Xaml.FrameworkElement 子の本物); // 読む種類の位置が、親の持つ定義の外を指していれば Trace の警告にする
}
