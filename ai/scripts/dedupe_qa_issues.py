#!/usr/bin/env python3
from __future__ import annotations
import argparse, re, sys
from pathlib import Path
SCRIPT_DIR=Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path: sys.path.insert(0,str(SCRIPT_DIR))
from ai_yaml import load_yaml_file

def key(issue: dict) -> str:
    loc=str(issue.get('location') or '').lower().strip(); cat=str(issue.get('category') or issue.get('type') or '').lower().strip(); title=str(issue.get('suggested_task_title') or issue.get('description') or '').lower(); title=re.sub(r'[^a-z0-9]+',' ',title).strip()[:80]; return f'{cat}|{loc}|{title}'
def dump_yaml(data: dict) -> str:
    try:
        import yaml; return yaml.safe_dump(data, sort_keys=False, allow_unicode=True)
    except Exception: return repr(data)
def main() -> int:
    ap=argparse.ArgumentParser(description='Deduplicate QA issues by category/location/title.'); ap.add_argument('issues_yaml'); ap.add_argument('--output', default=None); args=ap.parse_args()
    data=load_yaml_file(Path(args.issues_yaml)); issues=data.get('issues') if isinstance(data,dict) else []; issues=issues if isinstance(issues,list) else []
    seen=set(); deduped=[]
    for issue in issues:
        if not isinstance(issue,dict): continue
        k=key(issue)
        if k in seen: continue
        seen.add(k); deduped.append(issue)
    out=Path(args.output) if args.output else Path(args.issues_yaml); out.write_text(dump_yaml({'issues':deduped}), encoding='utf-8'); print(f'{len(issues)} -> {len(deduped)} issue(s): {out}'); return 0
if __name__=='__main__': raise SystemExit(main())
