# TODO番号で、起動済みのVisual Studioへ移動する

通常のレッスンでは、各READMEに案内したVisual Studio標準の **タスク一覧** を使います。このページのスクリプトは外部から移動する方法を調査したもので、レッスンには不要です。

`Scripts/Open-VisualStudioLocation.ps1` は、WindowsのRunning Object Table（ROT）からVisual StudioのDTEに接続します。新しいVisual Studioやソリューションは起動しません。拡張機能のインストールも不要です。

## 調べた方法

| 方法 | 起動済みの画面への移動 | 今回の用途 |
|---|---|---|
| `devenv.exe /Command` | `/Edit`と組み合わせた場合の実行制約がある | 新規起動時の操作向け。既存画面への移動には採用しない |
| 標準のタスク一覧 | IDE内でTODO一覧から移動できる | 外部ショートカットが要らない場合の候補 |
| PowerShell＋DTE | プロセスIDやソリューションを指定して接続できる | 外部ショートカットから使う方法として実装 |
| Visual Studio拡張機能 | IDE内に専用の操作を追加できる | 導入と保守が増えるため、現時点では作らない |

根拠となる公式資料：

- [DTEへの接続とROTの列挙](https://learn.microsoft.com/en-us/visualstudio/extensibility/launch-visual-studio-dte)
- [ファイルを開くOpenFile](https://learn.microsoft.com/en-us/dotnet/api/envdte.itemoperations.openfile)
- [行へ移動するGotoLine](https://learn.microsoft.com/en-us/dotnet/api/envdte.textselection.gotoline)
- [標準のタスク一覧](https://learn.microsoft.com/en-us/visualstudio/ide/using-the-task-list)
- [既存インスタンスでの/Editと/Commandの制約に関するMicrosoft Q&A](https://learn.microsoft.com/en-us/answers/questions/919213/vs2019-open-file-and-goto-line)

DTEとWin32はMicrosoftの公開APIです。このスクリプト自体は本リポジトリーで用意した道具です。

## 使用方法

Visual Studioを先に開きます。配布元リポジトリーのルートで次を実行します。実機確認にはWindows版PowerShell 7の `pwsh` を、`-STA`付きで使いました。

```powershell
pwsh -NoProfile -STA -File Scripts/Open-VisualStudioLocation.ps1 -ListInstances
```

TODOへ移動する例です。パスは自分の環境のものへ置き換えてください。

```powershell
pwsh -NoProfile -STA -File Scripts/Open-VisualStudioLocation.ps1 `
  -FilePath "D:/work/MyShogiSolution/MyEngine/src/Engine/Policy/Step01_Resign/ResignPolicy.cs" `
  -Todo Step01-01 `
  -SolutionPath "D:/work/MyShogiSolution/MyEngine.slnx"
```

`-Todo Step01-01` は、本体を表す `TODO[Step01-01]-[00]:` という文字列を検索します。ヒントは別ファイルなので、ヒント専用の `Step01-01-Hint01.cs` を `-FilePath` に渡し、`-Subtask 1` を加えると `TODO[Step01-01]-[01]:` の行へ移動します。検索するのは保存済みファイルではなく、Visual Studioのエディター内の現在のテキストです。未保存の編集で行が増えた場合も、そのテキストを基準に位置を求めます。ソースを編集・保存する操作は行いません。

100番以降も `-Todo Step01-HH100`、`-Todo Step01-HHH1000` のように指定できます。[番号の規則](LessonNumbering.md)と同じ表記です。

任意の文字列なら `-Todo` の代わりに `-Text "探したい文字列"`、行番号なら `-Line 25` も指定できます。文字列がない場合、複数箇所にある場合、行番号が範囲外の場合はエラーにします。TODOへ再び移動したい間は、対応するコメントを残してください。

## どのウィンドウを使うか

1. `-VisualStudioProcessId` があれば、そのプロセスだけを対象にします。
2. `-SolutionPath` があれば、そのソリューションを開いている画面だけを対象にします。両方の指定も可能です。
3. 対象の中で現在前面にあるVisual Studioを優先します。ランチャーやターミナルが前面の場合は、ウィンドウの重なり順で手前にあるVisual Studioを選びます。

指定したソリューションが見つからなくても、別の画面を代わりに使いません。最も手前の画面を判別できない場合はプロセスIDを指定してください。

通常は対象のウィンドウを前面にするよう要求します。Windowsのフォーカス制約により、前面化が許可されないこともあります。`-NoActivate` は前面化の要求を省きますが、Visual Studio内部ではファイルとカーソル位置を切り替えます。

## Windowsショートカットへの指定

Windowsの `.lnk` の実行先は `pwsh.exe`、引数は上記の `-NoProfile -STA -File ...` 以降にできます。ショートカットから使う場合は実行ファイル・スクリプト・対象ファイルのパスを絶対パスにします。`Open-VisualStudioLocation.ps1` と同じフォルダーの `VisualStudioAutomation.cs` も必要です。番号順のショートカット生成とデプロイへの組み込みは、まだ行っていません。

## 接続できない場合

- Visual Studioと同じWindowsユーザー・同じ昇格状態で実行してください。スクリプトは自動昇格しません。
- ダイアログが開いている、起動処理中などでDTEが応答できない場合があります。特定の一時的なCOMエラーは短時間再試行します。
- 実行ポリシーなどでPowerShellが禁止されている環境では、その環境の方針に従ってください。スクリプトからポリシーを変更しません。
- スクリプトはWindows PowerShell 5.1でも読める構文で記述していますが、このPCの `powershell.exe -File` は実行ポリシーで拒否されたため、5.1での実行は未確認です。動作確認済みなのはPowerShell 7です。実行ポリシーは変更していません。

## 検証

`Scripts/Test-VisualStudioNavigation.ps1` は、行が増える場合・改行形式・TODO未検出・重複を確認します。テスト自体はVisual Studioを操作しません。

このPCのVisual Studio 2026 Insidersで、２つの起動済みソリューションの列挙と、WCSC37のStep01-01への移動を実機確認しました。
