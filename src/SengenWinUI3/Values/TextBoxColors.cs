namespace SengenWinUI3;

/// <summary>TextBox の4つの状態ごとの色。<see cref="TextBox.SetColors"/> が使う。</summary>
public readonly record struct TextBoxColors : ILightweightColors
{
    /// <summary>ふだんの色。</summary>
    public TextBoxStateColors Normal { get; init; }
    /// <summary>ポインターを重ねたときの色。</summary>
    public TextBoxStateColors PointerOver { get; init; }
    /// <summary>フォーカスがあるときの色。</summary>
    public TextBoxStateColors Focused { get; init; }
    /// <summary>押せないときの色。</summary>
    public TextBoxStateColors Disabled { get; init; }

    void ILightweightColors.WriteTo(LightweightResourceTarget 書き先)
    {
        Normal.WriteTo(書き先, LightweightResourceStates.Normal);
        PointerOver.WriteTo(書き先, LightweightResourceStates.PointerOver);
        Focused.WriteTo(書き先, LightweightResourceStates.Focused);
        Disabled.WriteTo(書き先, LightweightResourceStates.Disabled);
    }
}
