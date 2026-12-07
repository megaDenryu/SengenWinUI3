using SengenWinUI3;
using static SengenWinUI3.UI;

namespace Gallery;

internal sealed class SelectionScene : Scene
{
    private static readonly Style 画面の見た目 = new() { Padding = new Thickness(16.Px), Spacing = 12.Px };
    private static readonly Style 部品の見た目 = new() { MinWidth = 240.Px };

    private readonly TextBlock 外せる項目 = TextBlock("取り外せる項目");
    private readonly ListView<string> 一覧 = ListView<string>([("A", TextBlock("項目 A")), ("B", TextBlock("項目 B"))], 部品の見た目);
    private readonly ComboBox<string> 候補欄 = ComboBox([("A", TextBlock("項目 A")), ("B", TextBlock("項目 B"))], "A", 部品の見た目);
    private readonly RadioButtons<string> 選択肢 = RadioButtons<string>([("A", TextBlock("項目 A")), ("B", TextBlock("項目 B"))], 部品の見た目);

    public SelectionScene(SceneRun 場面の進め方) : base(場面の進め方)
    {
        _ = 一覧.AddChoice("外せる", 外せる項目).OnSelectionChanged(値 => 選択を書く("ListView", 値));
        _ = 候補欄.OnSelectionChanged(値 => 選択を書く("ComboBox", 値));
        _ = 選択肢.OnSelectionChanged(値 => 選択を書く("RadioButtons", 値));
    }

    protected override Node Build() => StackPanel(画面の見た目).Children(
        TextBlock("選択の通知は場面の結果に出る。設定と項目操作のボタンでは選択の通知が出ず、先頭へ項目を差し込んでも、選んでいる値が替わらないことを確認する。"),
        TextBlock("ListView"), 一覧,
        TextBlock("ComboBox"), 候補欄,
        TextBlock("RadioButtons"), 選択肢,
        Button("値 B を設定する").OnClick(値Bを設定する),
        Button("未選択を設定する").OnClick(未選択を設定する),
        Button("先頭へ項目を差し込む").OnClick(先頭へ項目を差し込む),
        Button("一覧の項目を外して末尾へ戻す").OnClick(項目を外して戻す),
        Button("項目を全部破棄する").OnClick(項目を全部破棄する));

    private void 値Bを設定する()
    {
        _ = 一覧.SetSelected("B");
        _ = 候補欄.SetSelected("B");
        _ = 選択肢.SetSelected("B");
        Run.Report("3部品へ値 B を設定した");
    }

    private void 未選択を設定する()
    {
        _ = 一覧.ClearSelection();
        _ = 候補欄.ClearSelection();
        _ = 選択肢.ClearSelection();
        Run.Report("3部品へ未選択を設定した");
    }

    private void 先頭へ項目を差し込む()
    {
        _ = 一覧.InsertChoice(0, "差し込み", TextBlock("差し込んだ項目"));
        _ = 候補欄.InsertChoice(0, "差し込み", TextBlock("差し込んだ項目"));
        _ = 選択肢.InsertChoice(0, "差し込み", TextBlock("差し込んだ項目"));
        Run.Report("3部品の先頭へ項目を差し込んだ");
    }

    private void 項目を外して戻す()
    {
        if (外せる項目.IsDestroyed)
        {
            Run.Report("取り外せる項目は全破棄で破棄済みである");
            return;
        }
        外せる項目.Detach();
        _ = 一覧.AddChoice("外せる", 外せる項目);
        Run.Report("一覧の項目を外して末尾へ戻した");
    }

    private void 項目を全部破棄する()
    {
        _ = 一覧.DestroyChoices();
        _ = 候補欄.DestroyChoices();
        _ = 選択肢.DestroyChoices();
        Run.Report("3部品の項目を全部破棄した。値の設定は項目を差し込んでから行う。");
    }

    private void 選択を書く(string 部品名, string 値) => Run.Report($"{部品名}: 値 {値}");
}
