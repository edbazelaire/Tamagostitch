#!/usr/bin/env python3
import argparse
import datetime as dt
import json
import os
import pathlib
import re
import sys
import time
import urllib.error
import urllib.parse
import urllib.request


def load_config(path: pathlib.Path) -> dict:
    if not path.exists():
        return {}
    try:
        return json.loads(path.read_text(encoding="utf-8"))
    except Exception as exc:
        print(f"[AI Control] Ignoring invalid config {path}: {exc}", file=sys.stderr)
        return {}


def get_messages(token: str, channel_id: str, limit: int = 50) -> list[dict]:
    query = urllib.parse.urlencode({"limit": str(limit)})
    request = urllib.request.Request(
        f"https://discord.com/api/v10/channels/{channel_id}/messages?{query}",
        headers={
            "Authorization": f"Bot {token}",
            "User-Agent": "Tamagostitch-AI-Workflow",
        },
        method="GET",
    )
    with urllib.request.urlopen(request, timeout=20) as response:
        if response.status >= 300:
            raise RuntimeError(f"Discord returned HTTP {response.status}")
        return json.loads(response.read().decode("utf-8"))


def parse_timestamp(value: str) -> dt.datetime:
    return dt.datetime.fromisoformat(value.replace("Z", "+00:00"))


def parse_command(content: str, prefix: str, commands: set[str], task_id: str) -> str | None:
    text = content.strip()
    if prefix and text.startswith(prefix):
        text = text[len(prefix):].strip()

    match = re.match(r"^([a-zA-Z][a-zA-Z0-9_-]*)(?:\s+(.+))?$", text)
    if not match:
        return None

    command = match.group(1).lower()
    rest = (match.group(2) or "").strip()
    if command not in commands:
        return None
    if task_id and task_id.lower() not in rest.lower():
        return None
    return command


def main() -> int:
    parser = argparse.ArgumentParser(description="Wait for a safe Discord command.")
    parser.add_argument("--task-id", default="")
    parser.add_argument("--commands", nargs="+", default=["approve", "rerun", "stop"])
    parser.add_argument("--timeout-sec", type=int, default=3600)
    parser.add_argument("--poll-sec", type=int, default=10)
    parser.add_argument("--config", default="ai/config/notifications.json")
    parser.add_argument("--output", default="")
    args = parser.parse_args()

    config = load_config(pathlib.Path(args.config)).get("discord", {})
    token_env_var = config.get("bot_token_env_var", "DISCORD_BOT_TOKEN")
    channel_env_var = config.get("channel_id_env_var", "DISCORD_CHANNEL_ID")
    token = os.environ.get(token_env_var, "").strip()
    channel_id = os.environ.get(channel_env_var, "").strip()

    if not token or not channel_id:
        print(f"[AI Control] Set {token_env_var} and {channel_env_var} to enable Discord approvals.")
        return 2

    authorized_user_ids = {str(item) for item in config.get("authorized_user_ids", [])}
    if not authorized_user_ids:
        print("[AI Control] No authorized_user_ids configured; accepting commands from any user in the channel.")

    prefix = config.get("command_prefix", "!")
    commands = {item.lower() for item in args.commands}
    started_at = dt.datetime.now(dt.timezone.utc)
    deadline = time.monotonic() + max(args.timeout_sec, 0)

    print(f"[AI Control] Waiting for Discord command: {', '.join(sorted(commands))}")
    while time.monotonic() <= deadline:
        try:
            messages = get_messages(token, channel_id)
        except (urllib.error.URLError, RuntimeError) as exc:
            print(f"[AI Control] Discord polling failed: {exc}", file=sys.stderr)
            time.sleep(args.poll_sec)
            continue

        for message in reversed(messages):
            if message.get("author", {}).get("bot"):
                continue
            if authorized_user_ids and message.get("author", {}).get("id") not in authorized_user_ids:
                continue
            try:
                created_at = parse_timestamp(message["timestamp"])
            except Exception:
                continue
            if created_at < started_at:
                continue

            command = parse_command(message.get("content", ""), prefix, commands, args.task_id)
            if not command:
                continue

            decision = {
                "command": command,
                "task_id": args.task_id,
                "message_id": message.get("id"),
                "author_id": message.get("author", {}).get("id"),
                "timestamp": message.get("timestamp"),
                "content": message.get("content", ""),
            }
            if args.output:
                output_path = pathlib.Path(args.output)
                output_path.parent.mkdir(parents=True, exist_ok=True)
                output_path.write_text(json.dumps(decision, indent=2), encoding="utf-8")
            print(json.dumps(decision))
            return 0

        time.sleep(args.poll_sec)

    print("[AI Control] Timed out waiting for Discord command.")
    return 124


if __name__ == "__main__":
    raise SystemExit(main())
