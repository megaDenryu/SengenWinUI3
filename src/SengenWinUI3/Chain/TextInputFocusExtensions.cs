using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>キーボードのフォーカスが、文字を打てる部品にあるかを調べるチェーン。</summary>
public static class TextInputFocusExtensions
{
    /// <summary>
    /// この部品が載っている画面で、キーボードのフォーカスが、文字を打てる部品にあるか。部品が画面に載っていなければ false。
    /// 文字を打てる部品は、TextBox・PasswordBox・RichEditBox である。NumberBox・AutoSuggestBox・編集できる ComboBox は、中に TextBox を持つので、それにフォーカスがあれば true になる。
    /// </summary>
    public static bool IsTextInputFocused(this Node node)
    {
        node.ThrowIfDestroyed();
        WinUI.XamlRoot? 根 = node.Element.XamlRoot;
        if (根 is null) return false;
        return WinUI.Input.FocusManager.GetFocusedElement(根) is WinUI.Controls.TextBox or WinUI.Controls.PasswordBox or WinUI.Controls.RichEditBox;
    }
}
