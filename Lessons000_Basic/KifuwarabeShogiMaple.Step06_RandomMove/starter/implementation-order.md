# Step06：実装する順番

最初は下の **Step06-01** のファイルを開き、同じ番号の `TODO` を探してください。終わったら次の番号へ進みます。番号はこの段階の中での実装順で、ファイルやメソッドを改名する必要はありません。

前段階の必要な部品は完成済みという前提です。`Program.cs` や段階別の `Entry.cs`、型・定数・フィールドの宣言は準備済みです。

## 上から順に進める

- [ ] **Step06-01** [RandomMovePolicy.cs](src/Engine/Policy/Step06_RandomMove/RandomMovePolicy.cs) — `RandomMovePolicy`
  乱数の準備をする。

- [ ] **Step06-02** [RandomMovePolicy.cs](src/Engine/Policy/Step06_RandomMove/RandomMovePolicy.cs) — `Candidates`
  現在の局面から合法手を集める。

- [ ] **Step06-03** [RandomMovePolicy.cs](src/Engine/Policy/Step06_RandomMove/RandomMovePolicy.cs) — `ChooseMove`
  候補からランダムに選び、候補がなければ投了する。

- [ ] **Step06-04** [RandomMoveUsiProgram.cs](src/Protocol/Step06_RandomMove/RandomMoveUsiProgram.cs) — `ChooseMove`
  現在の局面をランダム方策へ渡す。

- [ ] **Step06-05** [RandomMoveUsiProgram.cs](src/Protocol/Step06_RandomMove/RandomMoveUsiProgram.cs) — `HandleCommand`
  positionを受け取り、それ以外はStep01の処理へ渡す。

## 確認するタイミング

１つ書いたらビルドして、書き間違いや型のエラーを確認します。途中は、まだ書いていないメソッドを呼ぶと `NotImplementedException` で止まります。１つ書くたびにプログラム全体が動くという意味ではありません。

この一覧が終わったら、この段階のREADMEにある実行と動作確認へ進みます。道具の名前を忘れたら [ヒント一覧](../hints/README.md)、作る動作を確認したいときは [問題文](../exercises/README.md) を開いてください。
