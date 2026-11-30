using System.Diagnostics;
using System.Text;

namespace Gallery;

// 見本のアプリが結果を書く先。デバッグの出力か、利用者が指定したファイルである。
internal sealed class ReportWriter
{
    private static readonly UTF8Encoding バイト順マークの無いUTF8 = new(encoderShouldEmitUTF8Identifier: false);

    private readonly Action<string> 文を書く;

    private ReportWriter(Action<string> 文を書く) => this.文を書く = 文を書く;

    internal static ReportWriter DebugOutput { get; } = new(static 文 => Debug.WriteLine(文));

    // ファイルを空にしてから、文を1つずつ追記する。
    internal static ReportWriter FromFilePath(string path)
    {
        string 書く先 = Path.GetFullPath(path);
        File.WriteAllText(書く先, "", バイト順マークの無いUTF8);
        return new ReportWriter(文 => File.AppendAllText(書く先, 文 + "\n", バイト順マークの無いUTF8));
    }

    internal void Write(string 文) => 文を書く(文);
}
