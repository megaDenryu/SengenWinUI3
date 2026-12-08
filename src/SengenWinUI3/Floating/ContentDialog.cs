using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>基準の XamlRoot に確認の画面を出し、閉じた結果を返す。</summary>
public sealed class ContentDialog : FloatingNode
{
    // WinUI は、同じ XamlRoot に同時に開ける ContentDialog を1つに限り、2つ目の ShowAsync は例外になる。出している画面を XamlRoot ごとに覚え、重なる呼び出しは出さずに結果で返す。この表を static に持つのは、状態の持ち主が個々の ContentDialog でなく XamlRoot だからである。弱い参照の表にして、表の項目の寿命を XamlRoot に付ける(`WindowExtensions` の Window ごとの表と同じ形)。
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<WinUI.XamlRoot, ContentDialog> 出している画面 = new();

    private readonly WinUI.Controls.ContentDialog 本物 = new();
    private readonly FloatingContent 中身置き場;
    private readonly DisplayedValue<WinUI.Controls.ContentDialog, string> 見出し;
    private readonly ContentDialogButtons ボタン; // 既定にするボタンが隠してあるかを確かめるために持つ

    internal ContentDialog(string title, Node content, ContentDialogButtons buttons)
    {
        見出し = new(本物, title, static (本物, 文字) => 本物.Title = 文字);
        ボタン = buttons;
        本物.PrimaryButtonText = buttons.Primary.ToWinUI();
        本物.SecondaryButtonText = buttons.Secondary.ToWinUI();
        本物.CloseButtonText = buttons.Close.ToWinUI();
        if (buttons.AllHidden)
        {
            System.Diagnostics.Trace.TraceWarning("ContentDialog のボタンが3つとも隠してある。利用者がボタンで閉じられない。少なくとも1つを表示する");
        }
        中身置き場 = new(this, 中身 => 本物.Content = 中身);
        中身置き場.SetContent(content);
    }

    /// <summary>
    /// 基準の XamlRoot へ表示する。同じ基準では繰り返し表示でき、別の基準へは付け替えない。
    /// 同じ XamlRoot に確認の画面が出ている間は、出さずに <see cref="ContentDialogNotShownResult"/> を返す。表示中に破棄すると <see cref="ContentDialogDestroyedResult"/> を返す。
    /// </summary>
    public async Task<ContentDialogResult> ShowAsync(Node anchor)
    {
        ThrowIfDestroyed();
        anchor.ThrowIfDestroyed();
        WinUI.XamlRoot 根 = anchor.Element.XamlRoot ?? throw new InvalidOperationException("ContentDialog の基準に XamlRoot が無い");
        AttachOnceTo(anchor, 本物.Hide);
        if (出している画面.TryGetValue(根, out _)) return new ContentDialogNotShownResult();
        本物.XamlRoot = 根;
        出している画面.Add(根, this);
        WinUI.Controls.ContentDialogResult 結果;
        try
        {
            結果 = await 本物.ShowAsync();
        }
        finally
        {
            _ = 出している画面.Remove(根);
        }
        if (IsDestroyed) return new ContentDialogDestroyedResult();
        return 結果 switch
        {
            WinUI.Controls.ContentDialogResult.Primary => new ContentDialogPrimaryResult(),
            WinUI.Controls.ContentDialogResult.Secondary => new ContentDialogSecondaryResult(),
            WinUI.Controls.ContentDialogResult.None => new ContentDialogCloseResult(),
            _ => throw new InvalidOperationException("WinUI が未知の ContentDialogResult を返した"),
        };
    }

    /// <summary>見出しの文字を替える。</summary>
    public ContentDialog SetTitle(string title)
    {
        ThrowIfDestroyed();
        見出し.Set(title);
        return this;
    }

    /// <summary>Enter を押したときに押されるボタンを決める。決めないと、どのボタンも既定にならない。</summary>
    public ContentDialog SetDefaultButton(ContentDialogDefaultButton defaultButton)
    {
        ThrowIfDestroyed();
        if (ボタン.IsHidden(defaultButton))
        {
            System.Diagnostics.Trace.TraceWarning($"ContentDialog の既定のボタン({defaultButton})が隠してある。WinUI は隠したボタンを既定にせず、Enter が効かない。表示するボタンを既定にする");
        }
        本物.DefaultButton = defaultButton.ToWinUI();
        return this;
    }

    /// <summary>中身を入れ替え、前の中身を破棄する。</summary>
    public ContentDialog SetContent(Node content)
    {
        ThrowIfDestroyed();
        中身置き場.SetContent(content);
        return this;
    }

    /// <summary>表示中なら閉じる。</summary>
    public void Hide() { ThrowIfDestroyed(); 本物.Hide(); }

    // 中身の破棄は、中身置き場を作ったときの登録で FloatingNode.Destroy が行う。
    internal override void OnDestroying() => 本物.Hide();
}
