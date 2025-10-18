# XRAT - Remote Administration Tool

XRAT 是一个基于 C# 开发的远程管理工具，采用客户端-服务器架构，通过 HTTP 协议进行通信。该工具支持多客户端连接、命令执行、文件下载、屏幕截图等功能。

## ⚠️ 重要声明

**本工具仅用于教育和授权的安全测试目的。使用前请确保您有适当的授权，并遵守相关法律法规。**

## 🚀 功能特性

### 服务器端功能
- **多客户端管理**: 同时管理多个连接的客户端
- **HTTP 通信**: 使用标准 HTTP 协议，确保通信可靠性
- **实时监控**: 心跳检测和客户端状态监控
- **命令队列**: 可靠的消息传递和响应跟踪
- **交互式 CLI**: 支持 Tab 补全和命令快捷键
- **日志系统**: 完整的日志记录功能

### 客户端功能
- **系统命令执行**: 执行任意系统命令
- **屏幕截图**: 捕获客户端屏幕
- **睡眠控制**: 可调节客户端轮询间隔

## 📋 系统要求

- **.NET Framework 4** 或更高版本
- **Windows 操作系统** (客户端需要 Windows.Forms 支持)
- **Visual Studio 2022** 
- **网络连接** (服务器和客户端之间)

## 🛠️ 编译部署

### 1. 环境准备

确保已安装以下软件：
- Visual Studio 2019/2022 或 .NET Framework 4.8 SDK
- Git (用于克隆代码)

### 2. 获取源码

```bash
git clone <repository-url>
cd XRAT
```

### 3. 编译项目

#### 方法一：使用 Visual Studio
1. 打开 `XRAT.sln` 解决方案文件
2. 选择 Release 配置
3. 右键解决方案 → "重新生成解决方案"

#### 方法二：使用命令行
```bash
# 编译服务器端
cd XRAT
msbuild XRAT.csproj /p:Configuration=Release

# 编译客户端
cd ../client
msbuild client.csproj /p:Configuration=Release
```

### 4. 输出文件

编译完成后，可执行文件位于：
- **服务器端**: `XRAT/bin/Release/XRAT.exe`
- **客户端**: `client/bin/Release/client.exe`

## ⚙️ 配置说明

### 服务器配置

服务器配置通过 `ip.ini` 文件进行设置：

```ini
[Server]
IP=127.0.0.1
Port=4000
Password=dhhdf23
```

**配置参数说明：**
- `IP`: 服务器监听地址 (默认: 127.0.0.1)
- `Port`: 服务器监听端口 (默认: 4000)
- `Password`: 客户端认证密码 (默认: dhhdf23)

### 客户端配置

客户端配置在 `XRatClient.cs` 中硬编码，需要修改以下常量：

```csharp
private const string SERVER_HOST = "192.168.44.1";  // 服务器IP地址
private const int SERVER_PORT = 4000;               // 服务器端口
private const string AUTH_PASSWORD = "dhhdf23";     // 认证密码
```

## 🚀 使用方法

### 1. 启动服务器

```bash
# 进入服务器目录
cd XRAT/bin/Release

# 启动服务器
XRAT.exe
```

服务器启动后会显示：
```
____  ___   __________    ________________
\   \/  /   \______   \  /  _  \__    ___/
 \     /     |       _/ /  /_\\  \|    |   
 /     \     |    |   \/    |    \    |   
/___/\  \    |____|_  /\____|__  /____|   
      \_/           \/         \/         
                   v 2.0.0

Multi-Client HTTP RAT Server >> XRat

[2024-01-01 12:00:00] [INFO] Server started on 127.0.0.1:4000
```

### 2. 启动客户端

```bash
# 进入客户端目录
cd client/bin/Release

# 启动客户端
client.exe
```

客户端启动后会显示：
```
Starting XRat Client V2...
Client started. Press any key to exit...
```

### 3. 服务器端操作

#### 基本命令

| 命令 | 简写 | 说明 |
|------|------|------|
| `help` | `h` | 显示帮助菜单 |
| `list` | `l` | 显示已连接的客户端 |
| `clear` | `cl` | 清屏 |
| `exit` | `e` | 退出服务器 |

#### 客户端选择

- 输入客户端编号选择客户端 (如: `0`, `1`, `2`)
- 使用 `return` 或 `r` 返回客户端列表

#### 客户端命令

| 命令 | 简写 | 说明 | 示例 |
|------|------|------|------|
| `cmd` | `c` | 执行系统命令 | `cmd dir` |
| `download` | `d` | 从URL下载文件 | `download http://example.com/file.exe` |
| `screenshot` | `s` | 截取屏幕 | `screenshot` |
| `sleep` | `sl` | 设置睡眠时间(秒) | `sleep 5` |

### 4. 使用示例

```
XRat> list
[*] Connected clients:
┌─────────────────────────────────────────────────────────────────────────────────────────────────────────────┐
│ # │ ID                    │ IP Address        │ Computer Name    │ Last Seen    │ Status
├─────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│  0 │ client_1234_567890   │ 192.168.1.100     │ DESKTOP-ABC123  │ 12:30:45     │ Online
└─────────────────────────────────────────────────────────────────────────────────────────────────────────────┘

XRat> 0
[*] Selected client: DESKTOP-ABC123 (192.168.1.100)

XRat[client_1234_567890]> cmd dir
[*] Command sent: dir

XRat[client_1234_567890]> screenshot
[*] Screenshot command sent

XRat[client_1234_567890]> return
[*] Returned to client list

XRat> exit
```

## 📁 项目结构

```
XRAT/
├── XRAT/                    # 服务器端项目
│   ├── Models/              # 数据模型
│   ├── MessageRouter/       # 消息路由
│   ├── UI/                  # 用户界面
│   ├── Handlers/            # 请求处理器
│   ├── Server.cs            # 服务器核心
│   ├── ClientManager.cs     # 客户端管理
│   ├── CommandManager.cs    # 命令管理
│   └── Program.cs           # 程序入口
├── client/                  # 客户端项目
│   ├── XRatClient.cs        # 客户端核心
│   └── Program.cs           # 程序入口
├── packages/                # NuGet 包
├── ip.ini                   # 服务器配置文件
└── README.md               # 项目说明文档
```

## 🔧 高级配置

### 修改服务器端口

编辑 `ip.ini` 文件：
```ini
[Server]
IP=0.0.0.0
Port=8080
Password=your_password
```

### 修改客户端连接地址

编辑 `client/XRatClient.cs` 文件：
```csharp
private const string SERVER_HOST = "your_server_ip";
private const int SERVER_PORT = 8080;
private const string AUTH_PASSWORD = "your_password";
```

### 调整客户端轮询间隔

在客户端代码中修改：
```csharp
private int _sleepTime = 5; // 默认5秒，可设置为1-300秒
```

## 🐛 故障排除

### 常见问题

1. **客户端无法连接服务器**
   - 检查服务器IP和端口配置
   - 确认防火墙设置
   - 验证网络连通性

2. **命令执行失败**
   - 检查客户端权限
   - 确认命令语法正确
   - 查看服务器日志

3. **屏幕截图失败**
   - 确认客户端有屏幕访问权限
   - 检查内存使用情况

### 日志文件

- **服务器日志**: `xrat_server.log`
- **控制台输出**: 实时显示连接状态和错误信息

## 📝 开发说明

### 添加新命令

1. 在 `XRatClient.cs` 的 `ProcessCommand` 方法中添加命令处理逻辑
2. 在 `CommandLineInterface.cs` 中添加相应的CLI命令
3. 更新帮助文档

### 扩展功能

- 文件上传功能
- 键盘记录功能
- 进程管理功能
- 注册表操作功能

## ⚖️ 法律声明

本工具仅供教育和授权的安全测试使用。使用者必须：

1. 确保拥有目标系统的合法授权
2. 遵守当地法律法规
3. 不得用于非法目的
4. 承担使用责任

## 📄 许可证

本项目采用 MIT 许可证。详见 LICENSE 文件。

## 🤝 贡献

欢迎提交 Issue 和 Pull Request 来改进本项目。

## 📞 联系方式

如有问题或建议，请通过以下方式联系：
- 提交 GitHub Issue
- 发送邮件至项目维护者

---

**再次提醒：请确保在合法授权的环境下使用本工具！**