namespace SengenWinUI3;

// 状態ごとの色の値の型(ButtonColors など)が実装する目印。どの項目のどの状態へどの塗りを書くかを、書き先へ渡す。
internal interface ILightweightColors
{
    void WriteTo(LightweightResourceTarget 書き先);
}
