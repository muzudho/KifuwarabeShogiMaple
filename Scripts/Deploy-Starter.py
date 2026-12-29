"""Deploy shared src and per-step studies, preserving learner code."""
import argparse
from pathlib import Path
import sys
import xml.etree.ElementTree as ET

from study_deployment import ExportError, apply_plan, make_plan, make_solution_plan
from lesson_workspace import load_workspace


def main():
    parser = argparse.ArgumentParser(description='同じ作業先のsrcへ部品を追加し、studiesへ復習用の入口を配置します。既定は確認だけです。')
    parser.add_argument('--step', type=int, choices=range(1, 13), required=True)
    parser.add_argument('--config', type=Path, help='作業先を記載したJSON設定。相対パスは設定ファイルの場所を基準にします。')
    location = parser.add_mutually_exclusive_group()
    location.add_argument('--solution-directory', type=Path, help='ソリューションを置くフォルダー。直下にプロジェクトフォルダーを作成します。')
    location.add_argument('--destination', type=Path, help='従来方式：作業用プロジェクトのルートを直接指定')
    parser.add_argument('--project-name', help='作成するプロジェクト名（--solution-directoryでは必須）')
    parser.add_argument('--previous', type=Path, action='append', default=None, help='以前の別の作業場所のsrcを取り込む場合。複数回指定できます。指定時は設定のprevious全体を置き換えます。')
    parser.add_argument('--apply', action='store_true', help='再確認してデプロイする（省略時は確認だけ）')
    parser.add_argument('--refresh', action='store_true', help='指定段階の教材と必要なスケルトンを更新する。配布時から編集されたファイルは保持します。')
    args = parser.parse_args()
    if args.config is not None:
        if args.destination is not None:
            parser.error('--configと従来方式の--destinationは併用できません。')
        try:
            settings = load_workspace(args.config)
        except ExportError as error:
            parser.error(str(error))
        for name, value in settings.items():
            if getattr(args, name) is None:
                setattr(args, name, value)
    if args.solution_directory is None and args.destination is None:
        parser.error('--config、--solution-directory、--destinationのいずれかが必要です。')
    args.previous = args.previous or []
    if args.solution_directory is not None and not args.project_name:
        parser.error('--solution-directoryには--project-nameが必要です。')
    if args.destination is not None and args.project_name:
        parser.error('--project-nameは--solution-directoryと組み合わせてください。')
    try:
        if args.config is not None:
            print(f'設定ファイル: {args.config.absolute()}')
        plan = (make_solution_plan(args.step, args.solution_directory, args.project_name, args.previous, refresh=args.refresh)
                if args.solution_directory is not None else make_plan(args.step, args.destination, args.previous, refresh=args.refresh))
        print(f'Step{plan.step:02d} デプロイ先: {plan.destination}')
        print(f'追加・管理更新: {len(plan.files)}ファイル。変更せず保持: {len(plan.kept)}ファイル。通常起動: Step{plan.active_step:02d}')
        print(f'別の作業場所から引き継ぐ部品: {plan.reused}ファイル。')
        for old, new in plan.renames.items():
            print(f'  名前変更 {old.as_posix()} -> {new.as_posix()}')
        for relative in plan.removals:
            print(f'  Guideへ統合後に削除 {relative.as_posix()}')
        for relative, origin in plan.origins.items():
            action = '追加' if plan.expected[relative] is None and relative not in plan.renames.values() else '更新'
            print(f'  {action} {relative.as_posix()} <- {origin}')
        for relative in plan.kept:
            print(f'  保持 {relative.as_posix()}')
        if not args.apply:
            print('確認のみ: ファイルもフォルダーも作成・変更していません。同じ指定へ --apply を追加すると再確認してデプロイします。')
            return 0
        apply_plan(plan)
        print(f'デプロイ完了: {plan.destination / plan.project_name}')
        print(f'復習用: {(plan.destination / plan.project_name).parent / f"studies/Step{plan.step:02d}/Step{plan.step:02d}.csproj"}')
        print('既存の自作src、コピー元、--previousの作業場所は上書きしていません。')
        return 0
    except (ExportError, OSError, ET.ParseError, UnicodeError) as error:
        print(f'デプロイ中止: {error}', file=sys.stderr)
        print('コピーや名前変更の途中でエラーになると、処理途中のファイルが残ることがあります。既存の自作コードや残った内容を自動削除しません。', file=sys.stderr)
        return 1


if __name__ == '__main__':
    sys.exit(main())
