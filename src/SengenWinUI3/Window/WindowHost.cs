using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// ウインドウの根の寿命を管理する。ウインドウの Closed を購読して根を破棄する道は、この型の1本だけである。
// 根は持ち主を持つ部品として扱われるので、ほかの親へ入れると例外になる。閉じた後に置こうとした根は、置かずに破棄する。
internal sealed class WindowHost : IContentOwner
{
    private readonly WinUI.Window ウインドウ;
    private readonly ContentSlot 根置き場;
    private ウインドウの寿命 寿命 = new 開いている();

    internal WindowHost(WinUI.Window ウインドウ)
    {
        this.ウインドウ = ウインドウ;
        根置き場 = new ContentSlot(this, 根の本物 => ウインドウ.Content = 根の本物);
        ウインドウ.Closed += 閉じたら後片付けをする;
    }

    // 閉じる途中と閉じた後は false。
    internal bool IsOpen => 寿命 switch
    {
        開いている => true,
        閉じている途中 => false,
        閉じた => false,
    };

    // 2回目は、新しい根を置いた後に前の根を破棄する。閉じた後は、新しい根を破棄して警告にする(ウインドウはもう Closed を起こさず、置いても根を破棄する時が来ないため)。
    internal void SetRoot(Node root)
    {
        bool 閉じた後か = 寿命 switch
        {
            開いている => false,
            閉じている途中 => false,
            閉じた => true,
        };
        if (閉じた後か)
        {
            System.Diagnostics.Trace.TraceWarning("閉じたウインドウへ根の部品を置こうとした。置かずに、渡された根を破棄する");
            root.Destroy();
            return;
        }
        根置き場.SetContent(root);
    }

    // ウインドウを閉じる。閉じる途中は IsOpen が false になり、閉じようとした知らせは呼び手が止められる。Close が例外を投げ、まだ閉じていないなら、開いている状態へ戻す。
    internal void Close()
    {
        if (!IsOpen) return;
        寿命 = new 閉じている途中();
        try
        {
            ウインドウ.Close();
        }
        catch
        {
            bool 閉じている途中のままか = 寿命 switch
            {
                開いている => false,
                閉じている途中 => true,
                閉じた => false,
            };
            if (閉じている途中のままか) 寿命 = new 開いている();
            throw;
        }
    }

    void IChildOwner.AdoptChild(Node child, Action 本物へ入れる) => child.BecomeChildOf(this, 本物へ入れる);

    void IChildOwner.ReleaseChild(Node child) => 根置き場.Release(child);

    void IContentOwner.RemoveChildElement(Node child) => 根置き場.Release(child);

    private void 閉じたら後片付けをする(object sender, WinUI.WindowEventArgs 出来事)
    {
        寿命 = new 閉じた();
        根置き場.DestroyContent();
    }

    private sealed record 開いている;
    private sealed record 閉じている途中;
    private sealed record 閉じた;
    private union ウインドウの寿命(開いている, 閉じている途中, 閉じた);
}
