namespace SengenWinUI3;

/// <summary>同じ XamlRoot に別の確認の画面か、この画面自身が出ていたため、出さなかった結果。WinUI は同時に開ける確認の画面を1つに限るので、出さずに返す。</summary>
public sealed record ContentDialogNotShownResult;
