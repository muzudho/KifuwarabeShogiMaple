"""Deploy shared src and per-step studies, preserving learner code."""
import argparse
from pathlib import Path
import sys
import xml.etree.ElementTree as ET

from study_deployment import ExportError, Plan, apply_plan, make_plan


def main():
    parser = argparse.ArgumentParser(description='同じ作業先のsrcへ部品を追加し、studiesへ復習用の入口を配置します。既定は確認だけです。')
    parser.add_argument('--step', type=int, choices=range(1, 13), required=True)
    parser.add_argument('--destination', type=Path, required=True, help='全段階で共用する作業用プロジェクトのルート')
    parser.add_argument('--previous', type=Path, action='append', default=[], help='以前の別の作業場所のsrcを取り込む場合。複数回指定できます。')
    parser.add_argument('--apply', action='store_true', help='再確認してデプロイする（省略時は確認だけ）')
    args = parser.parse_args()
    try:
        plan = make_plan(args.step, args.destination, args.previous)
        print(f'Step{plan.step:02d} デプロイ先: {plan.destination}')
        print(f'追加・管理更新: {len(plan.files)}ファイル。変更せず保持: {len(plan.kept)}ファイル。通常起動: Step{plan.active_step:02d}')
        print(f'別の作業場所から引き継ぐ部品: {plan.reused}ファイル。')
        for relative, origin in plan.origins.items():
            action = '追加' if plan.expected[relative] is None else '管理更新'
            print(f'  {action} {relative.as_posix()} <- {origin}')
        for relative in plan.kept:
            print(f'  保持 {relative.as_posix()}')
        if not args.apply:
            print('確認のみ: ファイルもフォルダーも作成・変更していません。同じ指定へ --apply を追加すると再確認してデプロイします。')
            return 0
        apply_plan(plan)
        print(f'デプロイ完了: {plan.destination / plan.project_name}')
        print(f'復習用: {plan.destination / f"studies/Step{plan.step:02d}/Step{plan.step:02d}.csproj"}')
        print('既存の自作src、コピー元、--previousの作業場所は上書きしていません。')
        return 0
    except (ExportError, OSError, ET.ParseError, UnicodeError) as error:
        print(f'デプロイ中止: {error}', file=sys.stderr)
        print('コピー途中のエラーでは追加途中のファイルが残ることがあります。既存の自作コードや残った内容を自動削除しません。', file=sys.stderr)
        return 1


if __name__ == '__main__':
    sys.exit(main())
