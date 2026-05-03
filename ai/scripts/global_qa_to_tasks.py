#!/usr/bin/env python3
from __future__ import annotations
import argparse, re, sys
from pathlib import Path
from typing import Any
SCRIPT_DIR=Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path: sys.path.insert(0,str(SCRIPT_DIR))
from ai_yaml import load_yaml_file

def slug(text: str) -> str: return re.sub(r'[^A-Za-z0-9]+','_',text.upper()).strip('_') or 'GLOBAL_QA_FINDINGS'
def yaml_dump(data: dict[str,Any]) -> str:
    try:
        import yaml; return yaml.safe_dump(data, sort_keys=False, allow_unicode=True, width=1000)
    except Exception:
        return repr(data)
def priority(sev: str) -> str: return {'critical':'critical','high':'high','medium':'medium','low':'low'}.get(sev.lower(),'medium')
def agent(issue: dict[str,Any]) -> str:
    rec=str(issue.get('recommended_agent') or '').strip()
    if rec in {'code','ui','ux','vfx','asset','qa'}: return rec
    cat=str(issue.get('category') or issue.get('type') or '').lower()
    if cat in {'visual','ui'}: return 'ui'
    if cat=='ux': return 'ux'
    if cat in {'technical','gameplay'}: return 'code'
    return 'qa'
def task_type(issue: dict[str,Any]) -> str:
    cat=str(issue.get('category') or issue.get('type') or '').lower(); sev=str(issue.get('severity') or '').lower()
    if cat in {'technical','gameplay'} or sev=='critical': return 'BUG'
    if cat in {'visual','ui'}: return 'POLISH'
    if cat=='ux': return 'UX'
    return 'QA'
def issues(path: Path) -> list[dict[str,Any]]:
    data=load_yaml_file(path); xs=data.get('issues') if isinstance(data,dict) else []
    return [x for x in xs if isinstance(x,dict)] if isinstance(xs,list) else []
def main() -> int:
    ap=argparse.ArgumentParser(description='Convert Global QA issues.yaml into orchestrator task YAML files.'); ap.add_argument('issues_yaml'); ap.add_argument('--tasks-root', default='ai/tasks'); ap.add_argument('--group', default='GLOBAL_QA_FINDINGS'); ap.add_argument('--qa-run', default=''); ap.add_argument('--status', default='ready', choices=['planned','ready','blocked']); args=ap.parse_args()
    xs=issues(Path(args.issues_yaml)); gid=slug(args.group)
    if not xs:
        print('No issues found; no tasks created.')
        return 0
    gdir=Path(args.tasks_root)/gid.lower().replace('_','-'); gdir.mkdir(parents=True, exist_ok=True)
    gf=gdir/'TASK_GROUP.yaml'
    if not gf.exists(): gf.write_text(yaml_dump({'id':gid,'status':'ready' if xs else 'planned','priority':'high','index':90,'title':'Global QA findings','summary':'Issues generated from end-user QA runs.'}), encoding='utf-8')
    created=[]
    for i,issue in enumerate(xs,1):
        tt=task_type(issue); a=agent(issue); tid=f'{tt}-{gid}-{i:03d}'; title=str(issue.get('suggested_task_title') or issue.get('description') or f'Fix QA issue {i}')
        acc=issue.get('acceptance_criteria') if isinstance(issue.get('acceptance_criteria'),list) else ['The issue is no longer visible or reproducible.','Relevant screenshots/logs are attached to validation artifacts.','No new console errors are introduced.']
        task={'id':tid,'status':args.status,'priority':priority(str(issue.get('severity') or 'medium')),'agent':a,'group':gid,'type':tt,'index':i,'title':title[:120],'summary':f'Generated from Global QA issue {issue.get("id", f"QA-{i:03d}")}.','goal':(str(issue.get('description') or '')+'\n\nExpected: '+str(issue.get('expected') or '')).strip(),'source':{'qa_run':args.qa_run,'issue_id':issue.get('id',f'QA-{i:03d}'),'location':issue.get('location',''),'evidence':issue.get('evidence',{})},'allowed_paths':['Assets/**','ai/**'],'disallowed_paths':['ProjectSettings/**','Packages/manifest.json'],'acceptance_criteria':acc,'validation':{'commands':['bash ai/scripts/validate_unity_task.sh .']}}
        if a in {'ui','ux','vfx','asset'} or str(issue.get('category') or '').lower() in {'visual','ui','ux'}: task['ui_validation']={'required':True,'source_qa_run':args.qa_run,'critic_threshold':8}
        out=gdir/f'{tid}.yaml'; out.write_text(yaml_dump(task), encoding='utf-8'); created.append(str(out))
    print('\n'.join(created) if created else 'No issues found; no tasks created.'); return 0
if __name__=='__main__': raise SystemExit(main())
