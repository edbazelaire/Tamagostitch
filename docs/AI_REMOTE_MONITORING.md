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
python ai/scripts/notify_ai_status.py --status info --title "Discord test" --artifacts artifacts/ai-validation --task-file ai/tasks/ai-orchestrator-workflow/ORGA-AI_ORCHESTRATOR_WORKFLOW-001.yaml
```

The validation script sends a Discord message automatically at the end:

```powershell
$env:UNITY_EXE = "/d/Logiciels/6000.3.8f1/Editor/Unity.exe"
& "C:\Program Files\Git\bin\bash.exe" "ai/scripts/validate_unity_task.sh" "." "ai/tasks/pet-visual-states/CODE-PET_VISUAL_STATES-004.yaml"
```

If `DISCORD_WEBHOOK_URL` is missing, validation still runs and the notification is skipped.

Discord messages include the task id, name, index, type, group, and summary when
`--task-file` is provided or when the equivalent explicit arguments are passed:

```powershell
python ai/scripts/notify_ai_status.py --status info --task-name "Connect cleanliness VFX" --task-index 4 --task-type CODE --task-group PET_VISUAL_STATES --task-summary "Connect thresholds to dirt, smell, and flies."
```

## Unity open vs closed

When Unity is closed, use the batch validator:

```powershell
& "C:\Program Files\Git\bin\bash.exe" "ai/scripts/validate_unity_task.sh" "." "ai/tasks/pet-visual-states/CODE-PET_VISUAL_STATES-004.yaml"
```

When Unity is already open for human work, agents should use Unity MCP or Editor
validation tools to run EditMode and PlayMode tests in the open editor. The shell
validator runs in `auto` mode by default; if it sees `Temp/UnityLockfile`, it
writes a blocked summary instead of launching a second Unity process.

After open-editor tests finish, record the evidence:

```powershell
python ai/scripts/record_open_editor_validation.py --task-file ai/tasks/pet-visual-states/CODE-PET_VISUAL_STATES-004.yaml --edit-result Passed --edit-total 24 --edit-passed 24 --play-result Passed --play-total 0 --play-passed 0
```

Then rerun the validator. It will reuse `artifacts/ai-validation/open-editor-validation.json`
and send the normal Discord status without opening another Unity instance.

To force batch mode after closing Unity:

```powershell
$env:AI_UNITY_VALIDATION_MODE = "batch"
& "C:\Program Files\Git\bin\bash.exe" "ai/scripts/validate_unity_task.sh" "." "ai/tasks/pet-visual-states/CODE-PET_VISUAL_STATES-004.yaml"
```

## Orchestrator channel

For a dedicated `orchestrator` channel, create a second Discord webhook and store it separately:

```powershell
setx DISCORD_ORCHESTRATOR_WEBHOOK_URL "https://discord.com/api/webhooks/..."
```

After `setx`, restart the terminal or Codex session.

Test the orchestrator idle notification:

```powershell
python ai/scripts/notify_orchestrator_idle.py --task-file ai/tasks/example-kitchen-game/CODE-EXAMPLE_KITCHEN_GAME-001.yaml --reason "Waiting for approval"
```

This is intended for moments when the task orchestrator has no active work and is waiting for your validation, a new task, or an explicit restart.

## Approval commands

Discord webhooks are one-way. To approve or relaunch tasks from your phone, create a Discord bot and give it read access to the private channel.

Set these local environment variables:

```powershell
$env:DISCORD_BOT_TOKEN = "..."
$env:DISCORD_CHANNEL_ID = "..."
```

Then an agent can wait for a safe command:

```powershell
python ai/scripts/wait_for_discord_command.py --task-id CODE-EXAMPLE_KITCHEN_GAME-001 --timeout-sec 3600 --output artifacts/ai-control/CODE-EXAMPLE_KITCHEN_GAME-001-decision.json
```

Supported phone messages:

```text
!approve CODE-EXAMPLE_KITCHEN_GAME-001
!rerun CODE-EXAMPLE_KITCHEN_GAME-001
!stop CODE-EXAMPLE_KITCHEN_GAME-001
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
