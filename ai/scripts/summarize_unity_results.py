#!/usr/bin/env python3
import argparse
import pathlib
import re
import xml.etree.ElementTree as ET


NOISY_LOG_PATTERNS = (
    "Microsoft.Extensions.Logging.",
    "System.Runtime.CompilerServices.",
    "System.Threading.Tasks.",
    "UnityEngine.Debug:LogError",
    "LoggerExtensions:Log",
    "Logger:<Log>",
    "UnityLogger:Log",
    "UnityEngine.DebugLogHandler:",
    "UnityEngine.Logger:",
    "UnityEngine.Debug:LogException",
    "Microsoft.AspNetCore.Http.Connections.Client.Log:",
    "TaskCanceledException:",
    "LogAssemblyErrors (0ms)",
    "abort_threads:",
    "[usbmuxd] Error:",
)


def parse_xml(path: pathlib.Path) -> dict:
    if not path.exists():
        return {"exists": False, "path": str(path)}
    try:
        root = ET.parse(path).getroot()
    except Exception as exc:
        return {"exists": True, "path": str(path), "parse_error": str(exc)}

    attrs = root.attrib
    return {
        "exists": True,
        "path": str(path),
        "total": attrs.get("total") or attrs.get("testcasecount"),
        "passed": attrs.get("passed"),
        "failed": attrs.get("failed"),
        "skipped": attrs.get("skipped") or attrs.get("inconclusive"),
        "result": attrs.get("result"),
    }


def extract_errors(log_path: pathlib.Path, limit: int = 40) -> list[str]:
    if not log_path.exists():
        return []
    lines = log_path.read_text(errors="replace").splitlines()
    pattern = re.compile(r"(error|exception|failed|fatal|compilation failed)", re.IGNORECASE)
    hits = []
    seen = set()
    for line in lines:
        clean = re.sub(r"<[^>]+>", "", line).strip()
        if not clean or not pattern.search(clean):
            continue
        if any(noisy in clean for noisy in NOISY_LOG_PATTERNS):
            continue
        if clean in seen:
            continue
        seen.add(clean)
        hits.append(clean)
    return hits[-limit:]


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--artifacts", default="artifacts/ai-validation")
    args = parser.parse_args()

    artifacts = pathlib.Path(args.artifacts)
    edit = parse_xml(artifacts / "EditMode-results.xml")
    play = parse_xml(artifacts / "PlayMode-results.xml")
    raw_errors = (
        extract_errors(artifacts / "unity-editmode.log")
        + extract_errors(artifacts / "unity-editmode-console.log")
        + extract_errors(artifacts / "unity-playmode.log")
        + extract_errors(artifacts / "unity-playmode-console.log")
    )
    errors = []
    seen_errors = set()
    for item in raw_errors:
        if item in seen_errors:
            continue
        seen_errors.add(item)
        errors.append(item)

    summary = []
    summary.append("# Unity AI Validation Summary")
    summary.append("")
    for name, data in [("EditMode", edit), ("PlayMode", play)]:
        summary.append(f"## {name}")
        if not data.get("exists"):
            summary.append(f"- Missing results: `{data['path']}`")
        elif data.get("parse_error"):
            summary.append(f"- XML parse error: {data['parse_error']}")
        else:
            summary.append(f"- Result: {data.get('result')}")
            summary.append(f"- Total: {data.get('total')}")
            summary.append(f"- Passed: {data.get('passed')}")
            summary.append(f"- Failed: {data.get('failed')}")
            summary.append(f"- Skipped/Inconclusive: {data.get('skipped')}")
        summary.append("")

    summary.append("## Errors / warnings of interest")
    if errors:
        for item in errors[:80]:
            summary.append(f"- {item[:500]}")
    else:
        summary.append("- No obvious error lines found in logs.")
    summary.append("")

    artifacts.mkdir(parents=True, exist_ok=True)
    out = artifacts / "summary.md"
    out.write_text("\n".join(summary), encoding="utf-8")
    print(out)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
