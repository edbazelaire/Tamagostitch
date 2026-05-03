#!/usr/bin/env python3
from __future__ import annotations
import argparse, json
from pathlib import Path
from datetime import datetime, timezone
IMAGE_EXTS={'.png','.jpg','.jpeg','.webp'}; VIDEO_EXTS={'.mp4','.mov','.webm','.gif'}; TEXT_EXTS={'.txt','.log','.md','.yaml','.yml','.json'}
def rel_list(root: Path, exts: set[str]) -> list[str]:
    if not root.exists(): return []
    return sorted(str(p.relative_to(root.parent)) for p in root.rglob('*') if p.is_file() and p.suffix.lower() in exts)
def main() -> int:
    ap=argparse.ArgumentParser(description='Collect Global QA artifacts into a manifest.'); ap.add_argument('run_dir'); args=ap.parse_args()
    rd=Path(args.run_dir); rd.mkdir(parents=True, exist_ok=True)
    manifest={'created_at':datetime.now(timezone.utc).isoformat(),'run_dir':str(rd),'screenshots':rel_list(rd/'screenshots',IMAGE_EXTS),'videos':rel_list(rd/'videos',VIDEO_EXTS),'logs':rel_list(rd/'logs',TEXT_EXTS),'state':rel_list(rd/'state',TEXT_EXTS),'reviews':rel_list(rd/'reviews',TEXT_EXTS)}
    out=rd/'manifest.json'; out.write_text(json.dumps(manifest,indent=2,ensure_ascii=False),encoding='utf-8'); print(out); return 0
if __name__=='__main__': raise SystemExit(main())
