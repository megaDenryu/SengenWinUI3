# SengenWinUI3

SengenWinUI3 は、WinUI 3 の部品を C# の式で構築・配線・更新するための薄いライブラリである。利用する側は部品の木を組み、出来事を処理へつなぎ、`Set〜` を呼んで表示を更新する。

核は部品の型と作る関数・型を保つチェーン・`Style`・値の型・親子と破棄を持つ。値の入れ物・購読と結ぶ仕組み・UI スレッドへ送る仕組み・実行中の条件表示・トースト・ウインドウごとの状態は、利用する側が自分で書く。

同じ考え方のライブラリに TypeScript(DOM)版の SengenUI と、Rust(egui)版の [SengenEgui](https://github.com/megaDenryu/SengenEgui) がある。

## 使い方

利用する側は、`using SengenWinUI3;` と `using static SengenWinUI3.UI;` で型と作る関数を取り込む。関数は自前の型で部品を返し、本物の WinUI の部品は公開しない。すべての公開の操作は UI スレッドで呼ぶ。

```csharp
using SengenWinUI3;
using static SengenWinUI3.UI;

sealed class EditScreen : Component
{
    private static readonly Style 画面の見た目 = new()
    {
        Padding = new Thickness(16.Px),
        Spacing = 12.Px,
    };
    private readonly TextBlock 結果 = TextBlock("保存前");

    protected override Node Build() => StackPanel(画面の見た目).Children(
        TextBlock("キャラクターを編集する"),
        結果,
        Button("保存").OnClick(保存する));

    private void 保存する() => 結果.SetText("保存した");
}
```

アプリの `Window` を持つファイルでは、`window.SetContent(new EditScreen())` で根を置く。2回目の `SetContent` では前の根を破棄し、ウインドウが閉じたときも根を破棄する。

Component の派生のコンストラクタでは、自分へ OnLoaded・OnUnloaded・OnSizeChanged・Style など本物を読む操作を呼ばない。その場で Build が走るためである。利用する側は構築した後のチェーンか、Build で作る根や子で登録する。Own と IsDestroyed は本物を読まない。

## 生の WinUI の画面へ置く

移行中の生の WinUI の木へ部品を置くときは NodeHost を使う。NodeHost は根を1つ持ち、Element で入れ物だけを公開する。次の例の window はアプリの Window である。

```csharp
var 文章 = TextBlock("移行中の画面");
var 入れ物 = new NodeHost(文章);
var 生の格子 = new Microsoft.UI.Xaml.Controls.Grid();
生の格子.Children.Add(入れ物.Element);
window.Content = 生の格子;
window.Closed += (_, _) => 入れ物.Destroy();
```

利用する側は SetContent(Node) で根を置き換え、Destroy() で根を破棄する。一時的な Unloaded では根を自動で破棄しない。利用する側は入れ物の Content を直接変更せず、この2つの操作を使う。生の型は完全修飾名か名前空間の別名で書き、SengenWinUI3 と同じ名前の型を衝突させない。

WinUI の型を公開の署名へ出すのは、移行の境目となる NodeHost と、Window を受ける WindowExtensions だけである。後の Popup.Open に渡す基準には、入れ物の中の文章のような Node を使える。Popup は基準が読み込み済みなら今開き、未読み込みなら内部で読み込みを待つ。同じ基準で Close と Open を何度でも行える契約である。Popup の位置は開いたときに1回だけ決まり、開いている間に基準が動いても付いていかない。

## 部品と更新

| 実装済みの部品 | 作る関数と主な操作 |
|---|---|
| `StackPanel` | `StackPanel(style)`・`Children(...)`・`AddChild`・`InsertChild`・`DestroyChildren` |
| `TextBlock` | `TextBlock(text, style)`・`SetText` |
| `Button` | `Button(text, style)` または `Button(content, style)`・`OnClick`・`SetContent`・`SetColors(ButtonColors)` |
| `Image` | `Image(uri, style)` または `Image(uri, new ImageDecodeWidth(width), style)`・`SetSource`。画素から作る元として `Image(BgraPixels, style)`・`SetSource(BgraPixels)`(`BgraPixels` は幅・高さと、アルファを掛けた BGRA のバイト列。`BgraPixels.TryFrom(width, height, bytes)` で作り、長さが幅×高さ×4 と合わなければ `BgraPixelsError` を返す)、元をまだ持たない `Image(style)` もある。`BgraPixels` はバイト列を写さずに持つので、`Image(BgraPixels, style)` か `SetSource` へ渡す前にバッファを書き換えると中身が変わる。作る関数 `Image(BgraPixels, style)` と `SetSource(BgraPixels)` は呼んだ時点で画像へ写すので、その後の書き換えは画像に影響しない |
| `ScrollViewer` | `ScrollViewer(content, style)`・`SetContent`・`ScrollToEnd`・`ScrollToEndAfterLayout`・`ScrollToTop`・`ScrollToChild`・`StickToEnd`・`SetColors(ScrollBarColors)`。`ScrollToEnd` は配置をその場でやり直してから末尾へ送る。`ScrollToEndAfterLayout` は配置をその場でやり直さず、次の配置が済んだ後に末尾へ送るので、中身を足すたびに呼んでよい(配置が済む前に何回呼んでも、送るのは1回) |
| `VirtualList<TItem, TRow>` | `VirtualList<TItem, TRow>(createRow, style)`・`SetItems`・`AddItem`・`InsertItem`・`ReplaceItem`・`RemoveItemAt`。`Style.Spacing` で行の間隔を当てる |
| `Grid` | `Grid(style)`・`Grid(rowDefinitions, columnDefinitions, style)`(定義は `GridLength` で、`GridAuto`・`GridStar`・`Px` のどれか)・`Children`・`AddChild`・`InsertChild`・`DestroyChildren`・`SetRowDefinitions`・`SetColumnDefinitions`(作るときと同じ数の `GridLength[]` で行の高さと列の幅を実行中に替える。数が違えば例外) |
| `Border` | `Border(content, style)`・`SetContent` |
| `Canvas` | `Canvas(style)`・`Children`・`AddChild`・`InsertChild`・`DestroyChildren` |
| `ContentControl` | `ContentControl(content, style)`・`SetContent`。中身を置くだけの Control で、フォーカスを受け、Tab キーで選べる |
| `LayoutPanel` | `LayoutPanel(layout, style)`・`Children`・`AddChild`・`InsertChild`・`DestroyChildren`。子の測り方と置き方を `NonVirtualizingLayout`(利用する側が派生して `MeasureOverride`・`ArrangeOverride` を書く。子は `NonVirtualizingLayoutContext` の `ChildCount`・`Measure(index, availableSize)`・`DesiredSize(index)`・`Arrange(index, rect)` で測り、置く)に任せる |
| `TextBox` | `TextBox(text, placeholderText, acceptsReturn, textWrapping, style)`・`SetText`・`Text`(今の文字を読む)・`OnTextChanged`・`SetColors(TextBoxColors)`・`Selection`(`TextSelection`。カーソルの位置は `Start`)・`SetSelection(selection)`(変更を通知しない)・`IsComposing`(日本語入力の変換中なら true) |
| `PasswordBox` | `PasswordBox(password, placeholderText, style)`・`SetPassword`・`OnPasswordChanged`・`ShowRevealButton(bool)`(押している間だけ文字を見せる目のボタンを出すか。既定は出す。false で隠す) |
| `NumberBox` | `NumberBox(value, minimum, maximum, style)`・`SetValue`・`OnValueChanged`。`value` と `SetValue` の引数と `OnValueChanged` の引数は `NumberBoxValue`(`EmptyNumber` が空の欄、`EnteredNumber(number)` が入っている数。`EnteredNumber` は NaN と無限大を渡すと例外)。利用者が欄を空にすると `OnValueChanged` は `EmptyNumber` を渡す。WinUI から届いた NaN と無限大も `EmptyNumber` として渡す |
| `Slider` | `Slider(value, minimum, maximum, stepFrequency, style)`・`SetValue`・`Value`(今の値を読む)・`OnValueChanged`・`SetSmallChange`・`SetLargeChange`・`IsThumbToolTipEnabled`・`SetColors(SliderColors)` |
| `CheckBox` | `CheckBox(isChecked, content, style)`・`SetIsChecked`・`OnCheckedChanged` |
| `ToggleButton` | `ToggleButton(isChecked, content, style)`・`SetIsChecked`・`OnCheckedChanged`・`SetColors(ToggleButtonColors)` |
| `ToggleSwitch` | `ToggleSwitch(isOn, header, style)`・`SetIsOn`・`OnToggled` |
| `HyperlinkButton` | `HyperlinkButton(content, style)` または `HyperlinkButton(content, navigateUri, style)`・`SetContent`・`OnClick` |
| `ListView<TValue>` | `ListView(style, valueComparer)`(選択肢を持たず、後から `AddChoice` で入れる)・`ListView(choices, style, valueComparer)`(未選択)・`ListView(choices, selected, style, valueComparer)`(`choices` は `(値, 部品)` の配列。`selected` が `choices` に無いときは Trace の警告を出して未選択のまま。`valueComparer` は値の比べ方で、`union` のように等しさが決まっていない型の値で渡す。省略すると既定の比べ方)・`AddChoice`・`InsertChoice`・`DestroyChoices`・`SetSelected(値)`・`ClearSelection`・`OnSelectionChanged(値)` |
| `ComboBox<TValue>` | `ComboBox(style, valueComparer)`(選択肢を持たず、後から `AddChoice` で入れる)・`ComboBox(choices, style, valueComparer)`(未選択)・`ComboBox(choices, selected, style, valueComparer)`(`choices` は `(値, 部品)` の配列。`selected` が `choices` に無いときは Trace の警告を出して未選択のまま。`valueComparer` は値の比べ方で、`union` のように等しさが決まっていない型の値で渡す。省略すると既定の比べ方)・`AddChoice`・`InsertChoice`・`DestroyChoices`・`SetSelected(値)`・`ClearSelection`・`OnSelectionChanged(値)` |
| `RadioButtons<TValue>` | `RadioButtons(style, valueComparer)`(選択肢を持たず、後から `AddChoice` で入れる)・`RadioButtons(choices, style, valueComparer)`(未選択)・`RadioButtons(choices, selected, style, valueComparer)`(`choices` は `(値, 部品)` の配列。`selected` が `choices` に無いときは Trace の警告を出して未選択のまま。`valueComparer` は値の比べ方で、`union` のように等しさが決まっていない型の値で渡す。省略すると既定の比べ方)・`AddChoice`・`InsertChoice`・`DestroyChoices`・`SetSelected(値)`・`ClearSelection`・`OnSelectionChanged(値)` |
| `FontIcon` | `FontIcon(glyph, style)`・`SetGlyph` |
| `SymbolIcon` | `SymbolIcon(symbol, style)`・`SetSymbol` |
| `ProgressBar` | `ProgressBar(progress, style)`・`SetProgress` |
| `ProgressRing` | `ProgressRing(isActive, progress, style)`・`SetProgress`・`SetIsActive` |
| `Rectangle` | `Rectangle(style)`・`SetDropShadow(ColorShadow)`・`ClearDropShadow()`・`BeginFillColorAnimation(duration, keyFrames)`(`ColorKeyFrame(Color, KeyTime)` の列を直線でつないだ塗りの色を止めるまで繰り返す。この長方形専用のブラシを持つので `Style` の共有ブラシの色は変わらない。動いている間に `Style` の `Fill` を当てても動きは置き換わらず、止めると最後に当てた `Fill` に戻る。`Fill` を当てていなければ止めた後も最初の途中経過の色)・`StopFillColorAnimation()`。角の丸みは Style の `CornerRadius`。ただし四隅が別の値の `PerCornerRadius` は例外になる |
| `Ellipse` | `Ellipse(style)`。固有の操作は無い |
| `Path` | `Path(PathData, style)`・`SetData`。`PathData` は SVG の道の文字列で、`PathData.TryFromString(text)` で作る(WinUI の図形へ変えられなければ `PathDataError` を返す。画面のスレッドで呼ぶ)。何も描かない輪郭は `PathData.Empty` |
| `Viewbox` | `Viewbox(content, style)`・`SetContent`。中身を縦横比を保って自分の大きさに合わせる |
| `Line` | `Line(start, end, style)`・`SetStart`・`SetEnd`(`start` と `end` は `Point`) |
| `CalendarDatePicker` | `CalendarDatePicker(date, style)`・`SetDate`・`OnDateChanged` |
| `ColorPicker` | `ColorPicker(color, style)`・`SetColor`・`OnColorChanged` |
| `Popup` | `Popup(content, offset, isLightDismissEnabled)`(`offset` は `Offset`)または `PopupAbove(content, isLightDismissEnabled)`(基準の上へ左端をそろえて出す)・`Open(anchor)`・`Close`・`SetContent` |
| `ContentDialog` | `ContentDialog(title, content, buttons)`(`buttons` は `ContentDialogButtons` で、`Primary`・`Secondary`・`Close` を名前付きで渡す)・`ShowAsync(anchor)`(結果は `ContentDialogResult` で、`ContentDialogPrimaryResult`・`ContentDialogSecondaryResult`・`ContentDialogCloseResult` のほか、同じ画面に SengenWinUI3 の確認の画面が出ている間は出さずに返す `ContentDialogNotShownResult` と、表示中に破棄したときの `ContentDialogDestroyedResult` がある。WinUI は同じ画面に確認の画面を1つしか出せないので、2つ目は出さない。数えるのは SengenWinUI3 の `ContentDialog` が出した画面だけで、WinUI の `ContentDialog` を直接出した画面は数えない)・`Hide`・`SetTitle`・`SetContent`・`SetDefaultButton(ContentDialogDefaultButton)`(Enter で押されるボタン。決めないとどれも既定にならない。隠したボタンを既定にすると WinUI は黙って無視するので、Trace の警告を出す) |
| `FilePicker` | 静的クラス。`FilePicker.PickFileAsync(anchor, extensions)`(`extensions` は選べる拡張子の列で、例は `[".exe"]`。空なら全部のファイル)。基準 `anchor` のウインドウを持ち主にしてファイルを1つ選ばせ、`FilePickResult`(`PickedFile`(`File` はフルパスの `FileInfo`)・`FilePickCancelled`・`FilePickFailed`(`Reason` は理由の文)の `union`)を返す。基準が画面に載っていなければ例外。画面を開けない環境の失敗は `FilePickFailed` |
| `Flyout` | `Flyout(content)` か `MenuFlyout(...)` を `button.Flyout(...)` で付ける |
| `MenuFlyout` | `MenuFlyout(params MenuFlyoutEntry[] items)`・`Hide`。`ContextFlyout(menu)` で右クリックの形にも付ける |
| `Component` | sealed の派生を作り、`Build()` で根を返す。作る関数を使わず `new` で作る |
| `NodeHost` | `new NodeHost(content)`・`Element`・`SetContent`・`Destroy`。生の木へ置く入れ物 |
| `SecondaryWindow` | `new SecondaryWindow(title, initialSize, content, onClosing)`(`initialSize` は `ViewSize`。`onClosing` は閉じるか残すかを `WindowClosingDecision` の `Close`・`KeepOpen` で返す)・`Show`・`Hide`・`SetTitle`・`IsDestroyed`・`Destroy`。主ウインドウとは別の OS のウインドウ。作った後は `Show` で出し、閉じると根を破棄する |

作る関数の Style 引数は省略でき、後から `.Style(style)` でも当てられる。作る時に決まる条件は、`Children` の引数の `condition ? node : null` で書く。

チェーンは型を保つ拡張メソッドで付ける。配置は、Grid の中の位置を `GridRow`・`GridColumn`・`GridRowSpan`・`GridColumnSpan` で、Canvas の中の位置を `CanvasLeft`・`CanvasTop` で書く。親が Grid・Canvas でないとき(WinUI は黙って無視する)と、番号が Grid の定義の数以上のとき(行や列の定義が1つも無い向きは、定義が1つあるものとして数える)は、子を入れたときか、親を持つ部品の位置を設定したときに Trace の警告を出す。`Control` の部品は `IsEnabled(bool)` で操作を受けるかを決め、`Focus()` でフォーカスを移す。どの部品にも、右クリックで開くメニューを `ContextFlyout(menu)` で、文字の説明を `ToolTip(text)` で付けられる。押せる部品(`Button`・`HyperlinkButton`)は、`button.Flyout(flyout)` か `button.Flyout(menu)` で、押したら開く浮かぶ部品を付ける。影と動きは、`Shadow(depth)`・`NoShadow()`・`OpacityTransition(duration)`・`BackgroundTransition(duration)`・`TranslationTransition(duration)`・`ScaleTransition(duration)`・`RotationTransition(duration)`・`Translation(offset)`(`offset` は `Offset`)・`Scale(x, y)`・`Rotation(angle)`(`angle` は `Degrees`。`90.Degrees` と書く)・`CenterPoint(center)`(`center` は `Point`)で付ける。`BackgroundTransition` は背景の色を替えるときにかかる時間を決め、`Border`・`Grid`・`StackPanel`・`Canvas`・`LayoutPanel` に付けられ、`Button`・`ToggleButton` では既定の 0.083 秒を置き換える。`BorderBrushTransition(duration)` は `Border` の、`ForegroundTransition(duration)` は `TextBlock` の、Style の色が替わるときにかかる時間を決める。色が動くのは単色から単色へ替わるときだけで、グラデーションとアクリルはすぐ替わる。`VirtualList` の行のように使い回す部品に付けると、中身を入れ替えるたびに色が動く。不透明度を繰り返し上下させるのは `PulseOpacity(lowest, period)`(`lowest` は `Ratio`)と `StopPulse()` である。`PulseOpacity` と暗黙の動き(`OpacityTransition`・`TranslationTransition`・`ScaleTransition`・`RotationTransition`)は一緒に使えず、後から呼んだ側が何もせずに Trace の警告を出す。点滅は部品の破棄で止まる。キーは `OnKeyDown`(子が処理した後)と `OnPreviewKeyDown`(子が処理する前。`Handled` を立てると子の既定の処理が起きない)、フォーカスは `OnGotFocus`・`OnLostFocus`、ポインターは `OnPointerEntered`・`OnPointerExited`・`OnPointerMoved`・`OnPointerPressed`・`OnPointerReleased`・`OnPointerCaptureLost`・`OnPointerCanceled`・`OnPointerWheelChanged`・`CapturePointer(input)`・`ReleasePointerCapture(input)`・`ReleasePointerCaptures()` で扱い、タップは `OnTapped`・`OnRightTapped`、キーの離しは `OnKeyUp` で受ける。

`OnKeyUp`・`OnPointerPressed`・`OnPointerReleased`・`OnPointerCaptureLost`・`OnPointerCanceled` は、`handledEventsToo: true` を渡すと、子の部品が処理済みにした出来事も受ける。同じ部品の同じ名前の出来事への登録は、この引数の値が違っても1回だけである。`PointerInput` は、出来事を受けた部品の左上からの `X`・`Y`(この2つを1つにまとめた `Position` も持つ)と、ボタンの変化の種類 `UpdateKind`(`PointerUpdateKind`)・ホイールの量 `MouseWheelDelta`・別の部品の左上からの位置 `GetPosition(node)` を持つ。`KeyInput` の `IsOriginalSource(node)` は、キーの出来事を最初に受けたのが `node` 自身かを返す。`PointerInput`・`KeyInput`・`TapInput`・`RightTapInput`・`KeyboardAcceleratorInput` の `Handled` は、出来事の処理が同期で返るまでに書く。`await` の後に書いても効かないので、Trace の警告を出す。

そのほかの共通のチェーンは次のとおりである。`Cursor(InputSystemCursorShape)` はポインターが上にあるときの OS のカーソルを決める。`Clip(rect)` は表示を `Rect` で切り抜く。`IsHitTestVisible(bool)` は当たり判定を受けるかを決め、`IsTabStop(bool)`(Control の部品)は Tab キーで止まるかを決める。`UpdateLayout()` は配置の計算をその場で終わらせる。`IsLoaded()` は部品が木に読み込まれているか(WinUI の `IsLoaded`)を返す。`IsTextInputFocused()` は、部品の載っている画面でフォーカスが文字を打てる部品(TextBox・PasswordBox・RichEditBox。NumberBox・AutoSuggestBox は中の TextBox)にあるかを返す。`OnKeyboardAcceleratorInvoked(key, modifiers, handler)` はキーの組み合わせ(`Key` は一覧に無いキーの値を持たないので、登録できないキーは渡せない。`KeyInput.Key` は一覧に無いキーが押されたら null。`VirtualKeyModifiers` は `None`・`Control`・`Menu`・`Shift`・`Windows` の組み合わせ)を受け、`KeyboardAcceleratorInput.Handled` を立てると他へ伝えない。ドラッグ&ドロップは、`OnDrop(onDragOver, onDrop)` の1回で受ける(部品の `AllowDrop` も true にする。WinUI は3つの設定のどれかが欠けると黙って何も起こさないので、別々に設定する口は持たない)。`onDragOver` は、受け入れる操作 `DataPackageOperation` を戻り値で返す(受け入れないなら `None`)。`onDragOver` へ渡す `DragOverInput` は `ContainsStorageItems` だけを持つ。`onDrop` へ渡す `DragInput` は `ContainsStorageItems`・`GetDeferral()`(読み終えたら `DragOperationDeferral.Complete()`)・`GetStorageItemsAsync()`(ドロップされた項目を、場所を持つファイル `DroppedFile`(`FileInfo` を持つ)かそれ以外 `DroppedOtherItem` かを区別した `DroppedItem` の並びで返す)を持つ。

状態ごとの色を持つ `Button`(`ButtonColors` の、ふだん・重ねた・押した・押せない)・`ToggleButton`(`ToggleButtonColors` の `Unchecked`(切れているとき)と `Checked`(入っているとき)が、それぞれ `ButtonColors` の4つの状態を持つ)・`TextBox`(`TextBoxColors` の `Normal`・`PointerOver`・`Focused`・`Disabled`。押した状態は無く、フォーカスを受けた状態がある)・`Slider`(`SliderColors` の `Track`・`TrackValue`・`Thumb` の3項目。それぞれ、ふだん・重ねた・押したの3つの状態へ同じ塗りを書く。押せない状態の色は持たない)と `ScrollViewer`(スクロールバーの畳んでいる間・広げている間・押せない間)は、`SetColors` で WinUI の lightweight styling の資源を書く。`ScrollBarColors` は、つまみの塗り(畳んでいる間 `CollapsedThumb`・広げている間 `ExpandedThumb`・押せない間 `DisabledThumb`)と、つまみの後ろの帯の塗り(広げている間 `ExpandedTrack`・押せない間 `DisabledTrack`)を持つ。スクロールバーの幅は資源では決められず、畳んだ細い表示を広げた表示へ固定する公開の設定も無いので、どちらも持たない。`TextBoxColors` の状態ごとの色は、背景・枠線に加えて文字の `Foreground` と、何も入力していないときの文字の `PlaceholderForeground` を持つ。資源はテンプレートが読み込みのときに1回引くので、`TextBox` と `Slider` の `SetColors` は木へ入れる前に呼ぶ。読み込まれた後に呼ぶと、書かずに Trace の警告を出す。`Button`・`ToggleButton`・`ScrollViewer` の `SetColors` は読み込まれた後に呼んでもよく、部品のテーマを一瞬だけ替えて戻して、新しい色を引き直させる。null の項目は書かないので、前に書いた色が残る。

部品の範囲と契約は [設計文書](docs/設計.md) にある。

## 見た目

利用する側は `static readonly Style` に名前を付けて共有し、`With(new Style { ... })` で派生を作る。null の項目は当てず、部品が持たない項目を当てると例外になる。どの項目を指定したかは、各項目の宣言が値を置くときに記録する。

| 部品 | 共通の幅・高さ・最小最大・Margin・寄せ方・Opacity に追加できる項目 |
|---|---|
| `StackPanel` | Padding・Background・BorderBrush・BorderThickness・CornerRadius・Orientation・Spacing |
| `LayoutPanel` | Background |
| `TextBlock` | Padding・Foreground・FontSize・FontWeight・FontFamily・TextWrapping・IsTextSelectionEnabled・TextAlignment・TextTrimming・LineHeight・CharacterSpacing |
| `Button`・`ScrollViewer`・`ContentControl` | Padding・Background・Foreground・BorderBrush・BorderThickness・CornerRadius・FontSize・FontWeight・FontFamily・CharacterSpacing・HorizontalContentAlignment・VerticalContentAlignment |
| `Grid` | Padding・Background・BorderBrush・BorderThickness・CornerRadius・RowSpacing・ColumnSpacing |
| `Border` | Padding・Background・BorderBrush・BorderThickness・CornerRadius |
| `Canvas` | Background |
| `ListView`・`ComboBox`・`RadioButtons`・`TextBox`・`PasswordBox`・`NumberBox`・`Slider`・`CheckBox`・`ToggleButton`・`ToggleSwitch`・`HyperlinkButton`・`ProgressBar`・`ProgressRing`・`CalendarDatePicker`・`ColorPicker` | Padding・Background・Foreground・BorderBrush・BorderThickness・CornerRadius・FontSize・FontWeight・FontFamily・CharacterSpacing・HorizontalContentAlignment・VerticalContentAlignment |
| `FontIcon` | Foreground・FontSize・FontWeight・FontFamily |
| `SymbolIcon` | Foreground。大きさは Width・Height で指定する |
| `Rectangle`・`Ellipse`・`Line`・`Path` | Fill・Stroke・StrokeThickness・StrokeLineCap・StrokeLineJoin。`Rectangle` はさらに CornerRadius |
| `VirtualList` | Spacing(縦に並べる行の間隔) |
| `Image`・`Viewbox` | 共通の項目のみ |

浮かぶ部品の `Popup`・`ContentDialog`・`MenuFlyout` は Style を受けない。`Popup` の中身の部品には Style を当てられる。

長さは `12.Px`、四辺の余白は `new Thickness(8.Px)` で渡す。`Style` の `CornerRadius` は四隅が同じなら `8.Px`、四隅が別なら `new PerCornerRadius(TopLeft, TopRight, BottomRight, BottomLeft)`(左上・右上・右下・左下の順)で渡す。切り抜きの範囲と `NonVirtualizingLayoutContext.Arrange` で子を置く範囲は `Rect(X, Y, Width, Height)` で渡す。文字と文字の間隔は、文字の大きさを 1 とする倍率の `new Em(0.04)`(負の値は字を詰める)で渡す。色の項目の `Brush` は `Color` のほか、`LinearGradientBrush(StartPoint, EndPoint, GradientStops)` と、後ろにあるアプリの中身をぼかして色を重ねる `AcrylicBrush(TintColor, TintOpacity, FallbackColor)` を受ける。`FallbackColor` は、OS の透明効果が切られているときと効かない場面で塗る単色で、ぼかしの量は指定できない。`StartPoint` と `EndPoint` は塗る図形の外接する長方形の中の割合の位置 `RelativePoint(Ratio X, Ratio Y)`(左上が (0, 0)、右下が (1, 1))、`GradientStop` は `Color` と `Ratio` の `Offset` の組である。横と縦の2つの長さの組は、位置なら `Point`(`new Point(4.Px, 36.Px)`)、位置の差(ずれ)なら `Offset`(`new Offset(0.Px, 40.Px)`)で渡す。長さどうしは `+`・`-`・数との積と商・比較・`Px.Max`・`Px.Min` で計算でき、`Point - Point` は `Offset`、`Point + Offset` は `Point` になる。`Point + Point` は無い。`ViewSize.Center` は左上を原点にした中心の `Point` である。Style のブラシとフォントは、作ったスレッドごとに分けて持つので、同じ `Style` の定数を別のスレッドで作った画面へ当てても、そのスレッドで新しく作られ、例外にならない。

## 寿命と出来事

`Detach()` は部品を今の親から外す。部品は資源を保持するので、利用する側は別の親へ入れ直せる。`Destroy()` は、親から外し、預けた資源を登録順に解き、OnDestroying、子孫の破棄の順に行う。2回目の Destroy は何もしない。破棄後の操作は例外になる。

利用する側は `node.Own(resource)`・`node.Own(detachedNode)`・`node.Own(floatingNode)` で資源と部品を預ける。チェーンの戻り値は元の具象型を保つ。利用する側でも解く資源の Dispose は、2回呼んでも害の無い形にする。破棄済みの部品へ預けると、資源をその場で解いて Trace の警告を出す。預けた部品を単独で破棄すると、預け先から外れる。Component の派生の中では `this.Own(...)` と書く。

Own(Node) は、預ける時点で親の無い部品を受ける。その後は預け先と同じ寿命の木へ出し入れでき、預け先の破棄時には現在の親から外して破棄する。UI スレッドへ送った反映の処理では、利用する側は Node の公開の IsDestroyed を読んで、破棄済みなら反映しない。

`OnLoaded(Action)` と `OnUnloaded(Action)` は、読み込みと取り外しが起きるたびに処理を呼ぶ。同じ部品の同じ出来事への2回目の登録は例外になる。登録は部品の破棄で解く。利用する側は破棄時の後片付けを Own に預ける。

入力と選択の部品を足す際は、On〜Changed は利用者が値を変えたときだけ呼ぶ。部品は本物に今あると知っている値(最後にプログラムが Set〜 で設定した値か、利用者の変更として最後に知らせた値)を保持し、現在値がその値と等しい出来事は、後から届いた場合も通知しない。利用者が最後の設定値へ戻した変更は通知する。内側の共通型 InputValue と、本物の現在値を読み直す契約を使う。

## 行の使い回しと見本

件数に上限の無い一覧は `VirtualList` で書く。行は Component と `IRecyclableRow<TItem>` を実装し、`Show(item)` で子の Set〜 を呼ぶ。行の作者は、項目に結び付いた資源を `Release()` で解く。核は行の購読を持たない。

VirtualList はスクロールを持たないので、利用する側は ScrollViewer の中に置く。ScrollViewer には高さの決まる配置が必要であり、StackPanel の中では高さが無限になって使い回しが効かない場合がある。置き方が守られていなくても WinUI は例外を出さないので、VirtualList は読み込まれた後に、外側に ScrollViewer が無いときと、ScrollViewer が窓より高く伸びているときに Trace の警告を出す(例外にはしない)。

`samples/Gallery/Scenes/VirtualListScene.cs` は、10000件の表示と項目の置き換えを示す。Gallery の場面の一覧は Scene の派生型を自動で列挙する。

## ビルド

ビルドには `global.json` で固定した .NET SDK を使う。

```powershell
# 実行場所: リポジトリのルート
dotnet build SengenWinUI3.sln --no-incremental
```

## 設計と規約

層・公開する型の契約・部品の範囲・性能の判断は [docs/設計.md](docs/設計.md) にある。C# の規約を読む入口は `.claude/commands/rule.md` である。

## ライセンス

MIT License。[LICENSE](LICENSE) を参照する。
