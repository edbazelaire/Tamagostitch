# AI remote monitoring with Discord

This project supports Discord notifications for Unity validation runs.

## Notification setup

1. Create a private Discord channel, for example `#tamagostitch-ai`.
2. In Discord, create a webhook for that channel and copy its URL.
3. Store the webhook URL locally. Do not commit it.

PowerShell, current terminal only:

```powershell
$env:DISCORD_WEBHOOK_URL = "https://discord.com/api/webhooks/..."
```

PowerShell, persistent user environment:

```powershell
setx DISCORD_WEBHOOK_URL "https://discord.com/api/webhooks/..."
```

After `setx`, restart the terminal or Codex session before running validation.

## Test notification

```powershell
python ai/scripts/notify_ai_status.py --status info --title "Discord test" --artifacts artifacts/ai-validation
```

The validation script sends a Discord message automatically at the end:

```powershell
$env:UNITY_EXE = "/d/Logiciels/6000.3.8f1/Editor/Unity.exe"
& "C:\Program Files\Git\bin\bash.exe" "ai/scripts/validate_unity_task.sh" "."
```

If `DISCORD_WEBHOOK_URL` is missing, validation still runs and the notification is skipped.

## Approval commands

Discord webhooks are one-way. To approve or relaunch tasks from your phone, create a Discord bot and give it read access to the private channel.

Set these local environment variables:

```powershell
$env:DISCORD_BOT_TOKEN = "..."
$env:DISCORD_CHANNEL_ID = "..."
```

Then an agent can wait for a safe command:

```powershell
python ai/scripts/wait_for_discord_command.py --task-id TAMAGO-001 --timeout-sec 3600 --output artifacts/ai-control/TAMAGO-001-decision.json
```

Supported phone messages:

```text
!approve TAMAGO-001
!rerun TAMAGO-001
!stop TAMAGO-001
```

For security, only keep simple allowlisted commands. Never allow arbitrary shell commands from Discord.

## Optional local config

Copy this file:

```text
ai/config/notifications.example.json
```

to:

```text
ai/config/notifications.json
```

Then add your Discord user ID to `authorized_user_ids` if using approval commands. The local config file is ignored by Git.
