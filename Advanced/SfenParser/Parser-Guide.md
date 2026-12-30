# 発展課題：SFENパーサーを自作する

初回のStep04では取り組みません。完成済みのSfenBoard.Readを使えるようになった後で、中身も作りたくなった人向けです。通常のソリューションには登録しません。

## 開始する

このフォルダーのSfenParser.csprojをVisual Studioで開きます。タスク一覧の説明を昇順にし、`Parser-`で絞り込みます。仕様は[SFEN盤面の読込](../../Lessons000_Basic/docs/References/MapleEngine.md#sfen)を参照します。

| 項目 | 実装すること |
| --- | --- |
| Parser-01 | 数字１文字を空マスの数にする |
| Parser-02 | １段だけ読む |
| Parser-03 | ９段を組み合わせる |
| Parser-04 | 成っていない駒を追加する |
| Parser-05 | 成駒を追加する |

ソースのTODOに実装要件、ドキュメントコメントに引数・戻り値・副作用があります。任意のヒントはhintsフォルダーのregion内です。ここで書いたコードを初回レッスンへコピーする必要はありません。

## 判定する

配布元リポジトリーのルートでビルドします。

```powershell
dotnet build Advanced/SfenParser/SfenParser.csproj -c Release
python Advanced/SfenParser/tools/Check-Parser.py --exercise 1 --target Advanced/SfenParser/bin/Release/net8.0/SfenParser.dll
```

課題番号を1～5に変えて、その問までを確認します。後の問が未実装でも判定できます。入力例に玉が２枚あることは、玉の枚数を検証する課題ではありません。
