#!/usr/bin/env python3
from __future__ import annotations
import argparse
from pathlib import Path

def read_text(path: Path, max_chars: int=12000) -> str:
    if not path.exists(): return ''
    text=path.read_text(encoding='utf-8', errors='replace')
    return text if len(text)<=max_chars else text[:max_chars]+'\n...[truncated]...\n'
def list_files(path: Path) -> list[str]:
    if not path.exists(): return []
    return sorted(str(p.relative_to(path)) for p in path.rglob('*') if p.is_file())
def main() -> int:
    ap=argparse.ArgumentParser(description='Build a prompt for the Global QA critic.')
    ap.add_argument('--run-dir', required=True); ap.add_argument('--profile', required=True); ap.add_argument('--project-root', default='.'); ap.add_argument('--output', default=None)
    args=ap.parse_args(); pr=Path(args.project_root); rd=Path(args.run_dir); out=Path(args.output) if args.output else rd/'reviews'/'global_qa_prompt.md'; out.parent.mkdir(parents=True, exist_ok=True)
    parts=[read_text(pr/'ai/prompts/global-qa-critic.md'), '\n# Project context entrypoints\n']
    for rel in ['ai/doc/INDEX.md','ai/doc/GLOBAL_QA.md','ai/doc/AGENT_ONBOARDING.md','ai/ui-system/style_guide.md','ai/ui-system/design_tokens.yaml']:
        p=pr/rel
        if p.exists(): parts.append(f'\n## {rel}\n```\n{read_text(p,8000)}\n```\n')
    parts.append(f'\n# Global QA profile: {args.profile}\n```yaml\n{read_text(pr/"ai/global-qa/profiles"/f"{args.profile}.yaml")}\n```\n')
    for rel in ['ai/global-qa/rubrics/end_user_review.yaml','ai/global-qa/rubrics/visual_bug_taxonomy.yaml']:
        parts.append(f'\n## {rel}\n```yaml\n{read_text(pr/rel)}\n```\n')
    if (rd/'manifest.json').exists(): parts.append(f'\n# Artifact manifest\n```json\n{read_text(rd/"manifest.json")}\n```\n')
    for sub in ['screenshots','videos','logs','state']:
        files=list_files(rd/sub); parts.append(f'\n## {sub}\n'+'\n'.join(f'- {sub}/{f}' for f in files)+'\n')
    for log in sorted((rd/'logs').glob('*'))[:5]:
        if log.is_file(): parts.append(f'\n## Log excerpt: {log.name}\n```\n{read_text(log,12000)}\n```\n')
    for state in sorted((rd/'state').glob('*'))[:8]:
        if state.is_file(): parts.append(f'\n## State excerpt: {state.name}\n```\n{read_text(state,8000)}\n```\n')
    parts.append('\n# Task\nReview the artifacts and produce the required Global QA Report, issues.yaml, and todo_candidates.md sections.\n')
    out.write_text('\n'.join(parts), encoding='utf-8'); print(out); return 0
if __name__=='__main__': raise SystemExit(main())
