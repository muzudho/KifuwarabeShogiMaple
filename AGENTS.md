# 将棋エンジン開発の作業方針

このリポジトリーはKifuwarabeShogiMapleのエンジン開発・研究・検証・実戦用配布に集中する。

- 本体のプロジェクトはKifuwarabeShogiMaple.Reference、ソースはそのsrc/以下。Engineが局面・評価・探索、Protocolが通信、Developmentが研究と回帰検査を担当する。
- 宿題GUI・教材・借用ライブラリー・教材用Scriptsは別リポジトリーKifuwarabeShogiMapleHomeworkで管理する。教材の変更をこのリポジトリーへ戻さない。
- 学習者の解答はKifuwarabeWCSC37側にある。エンジンの変更で自作コードを上書きしない。
- C#ファイルはWindowsでCRLF・UTF-8 BOMなしとし、読みやすい改行とインデントを保つ。
- dotnet build KifuwarabeShogiMaple.slnx -c Releaseでビルドする。USIの確認にはScripts/Test-Usi.py、学習済み評価の確認にはScripts/Test-AvoidPolicy.pyを使う。
- 研究用・対局用の既存設定と運用資料はdocs-internal、記事と棋譜解析はdocs/refに残す。実戦用配置と教材の配布を混同しない。
