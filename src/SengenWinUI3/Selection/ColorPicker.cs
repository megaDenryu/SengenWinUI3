using Windows.Foundation;
using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>色を選ぶ部品。色は自前の Color で受け渡す。</summary>
public sealed class ColorPicker : Node, IControlNode
{
    private static readonly EventBinding<WinUI.Controls.ColorPicker, TypedEventHandler<WinUI.Controls.ColorPicker, WinUI.Controls.ColorChangedEventArgs>, EventArgs> 色の出来事 = new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(EventArgs.Empty),
        static (本物, ハンドラ) => 本物.ColorChanged += ハンドラ,
        static (本物, ハンドラ) => 本物.ColorChanged -= ハンドラ);

    private readonly WinUI.Controls.ColorPicker 本物 = new();
    private readonly WiredInputValue<Color> 色;

    internal ColorPicker(Color color)
    {
        色 = WiredInputValue.Create(本物, color,
            static 本物 => Color.FromWinUI(本物.Color),
            static (本物, 値) => 本物.Color = 値.ToWinUI(),
            色の出来事);
    }

    internal override WinUI.FrameworkElement Element => 本物;

    WinUI.Controls.Control IControlNode.Control => 本物;

    /// <summary>色を替える。この操作では OnColorChanged を呼ばない。</summary>
    public ColorPicker SetColor(Color color)
    {
        ThrowIfDestroyed();
        色.Set(color);
        return this;
    }

    /// <summary>利用者が選んだ色を知らせる。最後の設定値か最後に知らせた値と等しい現在値は知らせない。2回目の登録は例外を投げる。</summary>
    public ColorPicker OnColorChanged(Action<Color> handler)
    {
        色.WireUserChange(this, nameof(OnColorChanged), handler);
        return this;
    }

    internal override void ApplyStyle(Style style) => ControlStyle.All.Apply(style, 本物, this);
}
