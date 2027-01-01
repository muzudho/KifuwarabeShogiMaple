# 将棋エンジン開発の作業方針

このリポジトリーはKifuwarabeShogiMapleのエンジン開発・研究・検証・実戦用配布に集中する。

- 本体のプロジェクトはKifuwarabeShogiMaple、ソースはそのsrc/以下。Engineが局面・評価・探索、Protocolが通信、Developmentが研究と回帰検査を担当する。
- 宿題GUI・教材・借用ライブラリー・教材用Scriptsは別リポジトリーKifuwarabeShogiMapleHomeworkで管理する。教材の変更をこのリポジトリーへ戻さない。
- 学習者の解答はKifuwarabeWCSC37側にある。エンジンの変更で自作コードを上書きしない。
- C#ファイルはWindowsでCRLF・UTF-8 BOMなしとし、読みやすい改行とインデントを保つ。
- dotnet build KifuwarabeShogiMaple.slnx -c Releaseでビルドする。USIの確認にはScripts/Test-Usi.py、学習済み評価の確認にはScripts/Test-AvoidPolicy.pyを使う。
- 研究用・対局用の既存設定と運用資料はdocs-internal、記事と棋譜解析はdocs/refに残す。実戦用配置と教材の配布を混同しない。

## 本体を読み、育てるための構成

- .csprojは１つ。役割名のEngine・Protocol・Developmentを使い、Step番号やNo番号で本体のフォルダー・ファイル・クラスを分けない。
- 投了の土台ResignPolicyは盤・局面・探索への依存を持たせず、後の機能は派生側へ追加する。
- 盤とその読込はBoard.cs、着手方策の土台と拡張はMovePolicy.csへまとめる。小さな学習用アプリケーションや通信処理の複製を追加しない。
- 部品の対応はコメントのNODE[番号]で表す。番号は固定IDで学習順ではない。同じ役割を改善・移動しても番号を保持し、既存番号を別の役割へ再利用しない。
- 新しい役割には未使用番号を追加する。分割・統合・削除時はdocs/EngineNodes.mdと宿題側の参照を確認し、削除番号は欠番として残す。
- 定期的な研究・改善もこの構成とNODEアンカーを保つ。構成やコメントの変更だけを棋力向上として扱わない。
- 構成を変えたらpython Scripts/Test-EngineStructure.pyを実行する。方策の共通部品は--probe-move-policiesで、その他の変更は既存の研究・USI検査で確認する。
