# XRat Server Help Diagram

## System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                        XRat Server v2.0                        │
├─────────────────────────────────────────────────────────────────┤
│  ┌─────────────┐    ┌─────────────┐    ┌─────────────┐        │
│  │   Client    │    │   Client    │    │   Client    │   ...  │
│  │   Manager   │    │   Manager   │    │   Manager   │        │
│  └─────────────┘    └─────────────┘    └─────────────┘        │
│         │                   │                   │              │
│         └───────────────────┼───────────────────┘              │
│                             │                                  │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │                HTTP Server (Port 4000)                     ││
│  │  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐        ││
│  │  │   Request   │  │   Command   │  │   Message   │        ││
│  │  │   Handler   │  │   Manager   │  │   Router    │        ││
│  │  └─────────────┘  └─────────────┘  └─────────────┘        ││
│  └─────────────────────────────────────────────────────────────┘│
│                             │                                  │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │              Command Line Interface (CLI)                  ││
│  │  • Tab completion                                          ││
│  │  • Command shortcuts                                       ││
│  │  • Real-time client status                                ││
│  │  • Interactive command execution                           ││
│  └─────────────────────────────────────────────────────────────┘│
└─────────────────────────────────────────────────────────────────┘
```

## Command Reference

### Basic Commands
```
┌─────────────┬─────────────────────────────────────────────────┐
│ Command     │ Description                                     │
├─────────────┼─────────────────────────────────────────────────┤
│ help (h)    │ Show this help menu                            │
│ list (l)    │ Display connected clients                      │
│ clear (cl)  │ Clear the screen                               │
│ exit (e)    │ Exit the server                                │
└─────────────┴─────────────────────────────────────────────────┘
```

### Client Selection
```
┌─────────────┬─────────────────────────────────────────────────┐
│ Command     │ Description                                     │
├─────────────┼─────────────────────────────────────────────────┤
│ <number>    │ Select client by index (1, 2, 3, ...)         │
│ <client_id> │ Select client by ID                            │
│ return (r)  │ Return to client list (when client selected)   │
└─────────────┴─────────────────────────────────────────────────┘
```

### Client Commands
```
┌─────────────┬─────────────────────────────────────────────────┐
│ Command     │ Description                                     │
├─────────────┼─────────────────────────────────────────────────┤
│ cmd (c)     │ Execute system command on client               │
│ download (d)│ Download and execute file from URL             │
│ pwd (p)     │ Show current directory on client               │
│ screenshot (s)│ Take screenshot of client screen            │
│ sleep (sl)  │ Set client sleep time (seconds)                │
└─────────────┴─────────────────────────────────────────────────┘
```

## Usage Flow

```
1. Start Server
   └── Load configuration from ip.ini
       └── Start HTTP server on configured port
           └── Start CLI interface

2. Client Connection
   └── Client connects to server
       └── Server registers client
           └── Client appears in list

3. Command Execution
   └── Select client (list → select)
       └── Send command (cmd, download, etc.)
           └── Wait for response
               └── Display result

4. Client Management
   └── Monitor client status
       └── Handle timeouts
           └── Update client information
```

## Features

### Enhanced CLI
- **Tab Completion**: Press Tab to auto-complete commands
- **Command Shortcuts**: Use short forms (h, l, c, d, p, s, sl, cl, e)
- **Real-time Status**: Live client status updates
- **Interactive Interface**: Easy client selection and command execution

### Client Capabilities
- **System Commands**: Execute any system command
- **File Operations**: Download and execute files
- **Screenshot**: Capture client screen
- **Sleep Control**: Adjust client polling interval
- **Directory Navigation**: Get current working directory

### Server Features
- **Multi-client Support**: Handle multiple clients simultaneously
- **HTTP Communication**: Standard HTTP protocol for reliability
- **Heartbeat Monitoring**: Automatic client timeout detection
- **Command Queue**: Reliable command delivery and response tracking
- **Logging**: Comprehensive logging system

## Configuration

The server configuration is loaded from `ip.ini`:

```ini
[Server]
IP=127.0.0.1
Port=4000
```

## Security Notes

- This tool is for educational and authorized testing purposes only
- Ensure you have proper authorization before using on any system
- Use responsibly and in accordance with applicable laws and regulations
