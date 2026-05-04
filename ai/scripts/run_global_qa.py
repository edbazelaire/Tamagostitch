#!/usr/bin/env python3
from __future__ import annotations
import argparse, json, subprocess, sys
from datetime import datetime
from pathlib import Path

def run(cmd: list[str], cwd: Path, check: bool=True):
    print('+ '+' '.join(cmd)); return subprocess.run(cmd, cwd=str(cwd), text=True, check=check)

def py() -> str:
    """Interpreter used for nested script calls (Windows-friendly)."""
    return sys.executable

def main() -> int:
    ap=argparse.ArgumentParser(description='Run the Global QA pipeline.'); ap.add_argument('--project-root', default='.'); ap.add_argument('--profile', default='smoke'); ap.add_argument('--run-dir', default=None); ap.add_argument('--review-cli', default='none', choices=['claude','codex','none','skip']); ap.add_argument('--generate-tasks', action='store_true'); ap.add_argument('--dry-run', action='store_true'); ap.add_argument('--issues-yaml', default=None); args=ap.parse_args()
    pr=Path(args.project_root).resolve(); stamp=datetime.now().strftime('%Y%m%d-%H%M%S'); rd=(Path(args.run_dir) if args.run_dir else pr/'artifacts'/'global-qa'/f'{stamp}-{args.profile}').resolve()
    for sub in ['screenshots','videos','logs','state','reviews','tasks']: (rd/sub).mkdir(parents=True, exist_ok=True)
    (rd/'run.json').write_text(json.dumps({'profile':args.profile,'project_root':str(pr),'run_dir':str(rd),'review_cli':args.review_cli,'dry_run':args.dry_run}, indent=2), encoding='utf-8')
    if args.dry_run: (rd/'logs'/'dry-run.log').write_text('Dry run: Unity capture was skipped.\n', encoding='utf-8')
    else:
        cap=pr/'ai/scripts/capture_global_qa_unity.sh'
        if cap.exists(): run(['bash',str(cap),str(pr),args.profile,str(rd)], cwd=pr, check=False)
        else: (rd/'logs'/'missing-capture-script.log').write_text('Missing capture_global_qa_unity.sh\n', encoding='utf-8')
    run([py(),'ai/scripts/collect_global_qa_artifacts.py',str(rd)], cwd=pr)
    run([py(),'ai/scripts/build_global_qa_prompt.py','--run-dir',str(rd),'--profile',args.profile,'--project-root',str(pr)], cwd=pr)
    run([py(),'ai/scripts/run_global_qa_review.py',str(rd),args.review_cli], cwd=pr)
    issues=Path(args.issues_yaml) if args.issues_yaml else rd/'reviews'/'issues.yaml'; review=rd/'reviews'/'global_qa_review.md'
    if not issues.exists() and review.exists():
        text=review.read_text(encoding='utf-8', errors='replace'); start=text.find('```yaml')
        if 'issues:' in text and start>=0:
            bs=text.find('issues:', start); be=text.find('```', bs)
            if bs>=0 and be>bs: issues.write_text(text[bs:be].strip()+'\n', encoding='utf-8')
        if not issues.exists(): issues.write_text('issues: []\n', encoding='utf-8')
    if args.generate_tasks:
        dedup=rd/'reviews'/'issues.deduped.yaml'
        run([py(),'ai/scripts/dedupe_qa_issues.py',str(issues),'--output',str(dedup)], cwd=pr)
        run([py(),'ai/scripts/global_qa_to_tasks.py',str(dedup),'--tasks-root',str(pr/'ai/tasks'),'--qa-run',str(rd),'--group','GLOBAL_QA_FINDINGS'], cwd=pr)
        run([py(),'ai/scripts/update_task_tracking.py'], cwd=pr, check=False)
    print(f'Global QA run ready: {rd}'); print(f'Review prompt: {rd/"reviews"/"global_qa_prompt.md"}'); return 0
if __name__=='__main__': raise SystemExit(main())
