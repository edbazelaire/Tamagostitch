#!/usr/bin/env python3
import argparse
import json
import os
import pathlib
import sys
import urllib.error
import urllib.request

from tasklib import parse_task_file


STATUS_COLORS = {
    "passed": 0x2ECC71,
    "failed": 0xE74C3C,
    "blocked": 0xF39C12,
    "info": 0x3498DB,
}


def load_config(path: pathlib.Path) -> dict:
    if not path.exists():
        return {}
    try:
        return json.loads(path.read_text(encoding="utf-8"))
    except Exception as exc:
        print(f"[AI Notify] Ignoring invalid config {path}: {exc}", file=sys.stderr)
        return {}


def read_summary(artifacts: pathlib.Path) -> str:
    summary_path = artifacts / "summary.md"
    if not summary_path.exists():
        return "No validation summary was generated."

    text = summary_path.read_text(encoding="utf-8", errors="replace").strip()
    if len(text) <= 1800:
        return text
    return text[:1750].rstrip() + "\n\n...(summary truncated)"


def shorten(value: str, limit: int = 450) -> str:
    text = " ".join(value.split())
    if len(text) <= limit:
        return text
    return text[: limit - 3].rstrip() + "..."


def load_task_metadata(path: str) -> dict:
    if not path:
        return {}
    task_path = pathlib.Path(path)
    if not task_path.exists():
        return {}
    task = parse_task_file(task_path)
    return {
        "id": task.id,
        "name": task.title,
        "index": str(task.index) if task.index else "",
        "type": task.task_type,
        "group": task.group,
        "summary": task.summary,
        "path": str(task.path),
    }


def post_discord(webhook_url: str, payload: dict) -> None:
    body = json.dumps(payload).encode("utf-8")
    request = urllib.request.Request(
        webhook_url,
        data=body,
        headers={
            "Content-Type": "application/json",
            "User-Agent": "Tamagostitch-AI-Workflow",
        },
        method="POST",
    )
    with urllib.request.urlopen(request, timeout=20) as response:
        if response.status >= 300:
            raise RuntimeError(f"Discord returned HTTP {response.status}")


def main() -> int:
    parser = argparse.ArgumentParser(description="Send AI workflow status to Discord.")
    parser.add_argument("--status", choices=["passed", "failed", "blocked", "info"], required=True)
    parser.add_argument("--project", default="Tamagostitch")
    parser.add_argument("--task-id", default="")
    parser.add_argument("--title", default="Unity validation finished")
    parser.add_argument("--artifacts", default="artifacts/ai-validation")
    parser.add_argument("--config", default="ai/config/notifications.json")
    parser.add_argument("--webhook-env-var", default="")
    parser.add_argument("--username", default="")
    parser.add_argument("--task-file", default="")
    parser.add_argument("--task-name", default="")
    parser.add_argument("--task-index", default="")
    parser.add_argument("--task-type", default="")
    parser.add_argument("--task-group", default="")
    parser.add_argument("--task-summary", default="")
    parser.add_argument("--dry-run", action="store_true")
    args = parser.parse_args()

    config = load_config(pathlib.Path(args.config)).get("discord", {})
    if config.get("enabled") is False:
        print("[AI Notify] Discord notifications disabled.")
        return 0

    webhook_env_var = args.webhook_env_var or config.get("webhook_env_var", "DISCORD_WEBHOOK_URL")
    webhook_url = os.environ.get(webhook_env_var, "").strip()

    artifacts = pathlib.Path(args.artifacts)
    mention = config.get("mention", "").strip()
    username = args.username or config.get("username", "Tamagostitch AI")
    metadata = load_task_metadata(args.task_file)
    task_id = args.task_id or metadata.get("id", "")
    task_name = args.task_name or metadata.get("name", "")
    task_index = args.task_index or metadata.get("index", "")
    task_type = args.task_type or metadata.get("type", "")
    task_group = args.task_group or metadata.get("group", "")
    task_summary = args.task_summary or metadata.get("summary", "")
    task_suffix = f" [{task_id}]" if task_id else ""
    status_label = args.status.upper()

    content = f"{mention}\n" if mention else ""
    content += f"**{args.project}{task_suffix}: {status_label}**"
    if task_name:
        content += f"\nTask: {task_name}"
    details = []
    if task_index:
        details.append(f"index {task_index}")
    if task_type:
        details.append(f"type {task_type}")
    if task_group:
        details.append(f"group {task_group}")
    if details:
        content += "\n" + " | ".join(details)
    if task_summary:
        content += f"\nSummary: {shorten(task_summary, 220)}"

    fields = [
        {"name": "Project", "value": args.project, "inline": True},
        {"name": "Status", "value": status_label, "inline": True},
    ]
    if task_id:
        fields.append({"name": "Task ID", "value": task_id, "inline": True})
    if task_name:
        fields.append({"name": "Task", "value": shorten(task_name, 256), "inline": False})
    if task_group or task_type or task_index:
        fields.append({
            "name": "Tracking",
            "value": " | ".join(
                item for item in [
                    f"Group: {task_group}" if task_group else "",
                    f"Type: {task_type}" if task_type else "",
                    f"Index: {task_index}" if task_index else "",
                ]
                if item
            ),
            "inline": False,
        })
    if task_summary:
        fields.append({"name": "Task summary", "value": shorten(task_summary), "inline": False})
    fields.append({"name": "Artifacts", "value": str(artifacts.resolve()), "inline": False})

    payload = {
        "username": username,
        "content": content,
        "embeds": [
            {
                "title": args.title,
                "description": read_summary(artifacts),
                "color": STATUS_COLORS[args.status],
                "fields": fields,
            }
        ],
    }

    if args.dry_run:
        print(json.dumps(payload, indent=2))
        return 0

    if not webhook_url:
        print(f"[AI Notify] Discord webhook not configured. Set {webhook_env_var} to enable notifications.")
        return 0

    try:
        post_discord(webhook_url, payload)
    except (urllib.error.URLError, RuntimeError) as exc:
        print(f"[AI Notify] Discord notification failed: {exc}", file=sys.stderr)
        return 1

    print("[AI Notify] Discord notification sent.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
