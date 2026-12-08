namespace SengenWinUI3;

/// <summary>ボタンの4つの状態ごとの色。<see cref="Button.SetColors"/> と <see cref="ToggleButtonColors"/> が使う。</summary>
public readonly record struct ButtonColors : ILightweightColors
{
    /// <summary>ふだんの色。</summary>
    public ButtonStateColors Normal { get; init; }
    /// <summary>ポインターを重ねたときの色。</summary>
    public ButtonStateColors PointerOver { get; init; }
    /// <summary>押している間の色。</summary>
    public ButtonStateColors Pressed { get; init; }
    /// <summary>押せないときの色。</summary>
    public ButtonStateColors Disabled { get; init; }

    // 選ばれた状態の中辞は、ToggleButton が入ったときの色に「Checked」を渡すためにある。ふつうのボタンは空にする。
    void ILightweightColors.WriteTo(LightweightResourceTarget 書き先) => WriteTo(書き先, "");

    internal void WriteTo(LightweightResourceTarget 書き先, string 選ばれた状態の中辞)
    {
        Normal.WriteTo(書き先, 選ばれた状態の中辞 + LightweightResourceStates.Normal);
        PointerOver.WriteTo(書き先, 選ばれた状態の中辞 + LightweightResourceStates.PointerOver);
        Pressed.WriteTo(書き先, 選ばれた状態の中辞 + LightweightResourceStates.Pressed);
        Disabled.WriteTo(書き先, 選ばれた状態の中辞 + LightweightResourceStates.Disabled);
    }
}
