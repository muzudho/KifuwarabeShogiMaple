"""One ordered guide per step: preparation, tasks, requirements, and checking."""
import json
from pathlib import Path
from lesson_numbering import todo_id, spec_filename


def render_guide(step, lesson, entries, verification, *, deployed=False, source_root=None):
    source_root=Path(source_root or Path(__file__).resolve().parents[1])
    content_path=Path(lesson).parent/'lesson-content.json'
    content=json.loads(content_path.read_text(encoding='utf-8')).get(str(step),{}) if content_path.is_file() else {}
    title=content.get('title',f'Step{step:02d}：この段階を実装する')
    introduction=content.get('introduction','このステップで作る処理を、タスク一覧の番号順に実装します。')
    root=source_root.as_posix().replace("'","''")
    code_prefix='../../src/' if deployed else 'starter/src/'
    specs=f'../docs/Step{step:02d}/' if deployed else 'docs/'
    active=[(i,e) for i,e in enumerate(entries,1) if not e.get('prepared')]
    prepared=[(i,e) for i,e in enumerate(entries,1) if e.get('prepared')]
    first=todo_id(step,active[0][0]) if active else ''
    text=f'''# {title}

{introduction.strip()}

このステップは、このGuideの上から順に進めてください。

1. [事前準備](#事前準備)
2. [タスク一覧を開いて始める](#タスク一覧を開いて始める)
3. [実装すること](#実装すること)・[実装する順番](#実装する順番)
4. [実装後の判定](#実装後の判定)

## 事前準備

**すでにこのStepをデプロイ済みなら、次の「タスク一覧を開いて始める」へ進みます。**

初めてこのStepに取り組むときは、デプロイと判定に使う設定ファイルを用意し、次のコマンドで配置を確認します。

```powershell
Set-Location -LiteralPath '{root}'
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step {step}
```

表示を確認し、配置する場合は `--apply` を付けます。

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step {step} --apply
```

自作のsrcを保持し、新しい部品とこのStepの入口を追加します。配置後は、作業先のソリューションを開き、Step{step:02d}プロジェクトの **Step{step:02d}-Guide.md** から進めてください。

<details>
<summary>同じStepの教材を新版に更新するとき</summary>

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step {step} --refresh
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step {step} --refresh --apply
```

未編集の教材を更新し、自作コードや追記したメモは保持します。自作コードを初期化してやり直す操作ではありません。

</details>

## タスク一覧を開いて始める

1. Visual Studioで、このStepの作業用プロジェクトを開きます。
2. **［表示］→［タスク一覧］** を開きます。ショートカットは **Ctrl+\\ を押してから T** です。
3. **［説明］列を昇順**にして、検索欄へ **`Step{step:02d}-`** と入力します。
4. 最初の **{first}** から始めます。`[01] 仕様参照`で読む資料・節を確認し、仕様を読んでから`[00] 実装`をダブルクリックします。

`[02]`以降のヒントは、困ったときだけ開きます。本文は別のC#ファイルの `#region ヒント本文` にあります。実装するのは `[00]` の箇所です。

**タスク一覧に出ないときは、ファイルを保存して、このStepのプロジェクトを一度ビルドしてください。** それでも出ない場合は、表示範囲・コメントの選択・検索欄の段階番号を確認します。

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。下の一覧にある課題の順に進めてください。

## 実装すること

{content.get('problem','この段階のチェック項目を実装します。').strip()}

'''
    if content.get('foundation'):
        text+='使う土台：'+content['foundation'].strip()+'\n\n'
    text+='取り次ぎ・起動・確認用表示などの共通用具は準備済みです。\n\n## 実装する順番\n\n'
    for index,e in active:
        label=todo_id(step,index)
        text+=f'- [ ] **{label}** [{Path(e["file"]).name}]({code_prefix}{e["file"]}) — `{e["member"]}`\n  {e["goal"]}\n\n'
        for section in e.get('explanation', []):
            text+='  **'+section['title']+'**\n\n'
            text+='\n'.join('  '+line if line else '' for line in section['text'].splitlines())+'\n\n'
        if e.get('requirements'):
            text+='  **実装要件（必須）：**\n\n'+''.join('  - '+r+'\n' for r in e['requirements'])+'\n'
        text+=f'  **実装前に必ず読む：** [仕様参照]({specs}{spec_filename(step,index)})\n\n'
        if e.get('check_exercise'):
            text+=f'''  **ここまでの判定：** 配布元リポジトリーのルートで実行します。後の問が未実装でも、この問までを判定できます。

  ```powershell
  python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step {step} --exercise {e['check_exercise']}
  ```

'''
    text+='１つ書いたら保存してビルドします。途中では、未実装のメソッドを呼ぶとNotImplementedExceptionで止まることがあります。一覧が終わったら、次の自動判定へ進みます。\n\n'
    if prepared:
        text+='<details>\n<summary>準備済みの部品（実装不要）</summary>\n\n'
        text+='\n'.join(f'- {todo_id(step,i)}：`{e["member"]}` — {e["prepared_reason"]}' for i,e in prepared)+'\n\n</details>\n\n'
    text+=verification.strip()+'\n\n'
    if content.get('checks'):
        text+='<details>\n<summary>手動で確かめる動作例・お手本の実行（任意）</summary>\n\n'+content['checks'].strip()+'\n\n</details>\n\n'
    text+=f'''## 必要なときに開く資料

- [このStepの仕様参照先一覧]({specs}Step{step:02d}-Specifications.md)
- [ヒント一覧](hints/Step{step:02d}-Hints.md)
- [項目別ヒント](hints/tasks/Step{step:02d}-HintIndex.md)

仕様には共通の規約が、メソッドのドキュメントコメントには引数・戻り値・副作用が書かれています。実装要件は必須、ヒントは任意です。
'''
    if not deployed and content.get('source_notes'):
        text+='\n<details>\n<summary>スケルトンを直接利用するときの補足</summary>\n\n'+content['source_notes'].strip()+'\n\n</details>\n'
    if content.get('extra'):
        text+='\n<details>\n<summary>補足</summary>\n\n'+content['extra'].strip()+'\n\n</details>\n'
    if content.get('advanced'):
        advanced=(source_root/content['advanced']).as_posix()
        text+=f'\n## 内部も自作したくなったら（任意）\n\n[発展課題を開く]({advanced})。初回の合格や次のStepへ進むために取り組む必要はありません。\n'
    return text
