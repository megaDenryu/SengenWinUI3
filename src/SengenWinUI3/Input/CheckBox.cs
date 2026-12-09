using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>2つの状態だけを持つチェック欄。</summary>
public sealed class CheckBox : Node, IControlNode
{
    private readonly WinUI.Controls.CheckBox 本物 = new();
    private readonly WiredInputValue<bool> 入っているか;

    internal CheckBox(bool isChecked, string content)
    {
        本物.Content = content;
        入っているか = CheckedValue.Create(本物, isChecked);
    }

    internal override WinUI.FrameworkElement Element => 本物;
    WinUI.Controls.Control IControlNode.Control => 本物;

    /// <summary>プログラムから値を設定する。この操作では変更を通知しない。</summary>
    public CheckBox SetIsChecked(bool isChecked)
    {
        ThrowIfDestroyed();
        入っているか.Set(isChecked);
        return this;
    }

    /// <summary>利用者の変更を通知する。最後の設定値へ戻した変更も通知する。2回目の登録は例外になる。</summary>
    public CheckBox OnCheckedChanged(Action<bool> handler)
    {
        入っているか.WireUserChange(this, nameof(OnCheckedChanged), handler);
        return this;
    }

    internal override void ApplyStyle(Style style) => ControlStyle.All.Apply(style, 本物, this);
}
