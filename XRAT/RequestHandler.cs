using System;
using System.Text;
using System.IO;

namespace XRAT.Server
{
    public class RequestHandler
    {
        private readonly ClientManager _clientManager;
        private readonly CommandManager _commandManager;
        private readonly Configuration _config;

        public RequestHandler(ClientManager clientManager, CommandManager commandManager, Configuration config)
        {
            _clientManager = clientManager;
            _commandManager = commandManager;
            _config = config;
        }

        public string HandleRequest(HttpParser.HttpRequest request, string clientIP = "")
        {
            try
            {
                var path = request.Path?.ToLower() ?? "";

                switch (path)
                {
                    case "/api/auth":
                        return HandleAuth(request, clientIP);
                    case "/api/heartbeat":
                        return HandleHeartbeat(request);
                    case "/api/commands":
                        return HandleGetCommands(request);
                    case "/api/response":
                        return HandleResponse(request);
                    default:
                        return HttpGenerator.GenerateNotFoundResponse();
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Error handling request: {ex.Message}");
                return HttpGenerator.GenerateInternalServerErrorResponse(ex.Message);
            }
        }

        private string HandleAuth(HttpParser.HttpRequest request, string clientIP)
        {
            try
            {
                var authData = SimpleJson.Parse(request.Body);
                var clientId = authData.Get("clientId");
                var password = authData.Get("password");

                if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(password))
                {
                    return HttpGenerator.GenerateBadRequestResponse("Missing clientId or password");
                }

                if (password != _config.Password)
                {
                    return HttpGenerator.GenerateErrorResponse(401, "Unauthorized");
                }

                // 添加客户端
                _clientManager.AddClient(clientId, clientIP, "");

                // 简洁的客户端上线显示
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[*] Client {clientId} connected from {clientIP}");
                Console.ResetColor();
                Console.WriteLine();
                
                // 显示命令行提示符
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write("XRat> ");
                Console.ResetColor();

                var response = new SimpleJson();
                response.Set("status", "AUTH_OK");
                return HttpGenerator.GenerateOkResponse(response.ToString());
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Error in authentication: {ex.Message}");
                return HttpGenerator.GenerateInternalServerErrorResponse("Authentication failed");
            }
        }

        private string HandleHeartbeat(HttpParser.HttpRequest request)
        {
            try
            {
                var heartbeatData = SimpleJson.Parse(request.Body);
                var clientId = heartbeatData.Get("clientId");

                if (string.IsNullOrEmpty(clientId))
                {
                    return HttpGenerator.GenerateBadRequestResponse("Missing clientId");
                }

                if (_clientManager.IsClientConnected(clientId))
                {
                    _clientManager.UpdateClientHeartbeat(clientId);
                    return HttpGenerator.GenerateOkResponse("{\"status\":\"OK\"}");
                }
                else
                {
                    return HttpGenerator.GenerateOkResponse("{\"status\":\"CLIENT_NOT_FOUND\"}");
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Error in heartbeat: {ex.Message}");
                return HttpGenerator.GenerateInternalServerErrorResponse("Heartbeat failed");
            }
        }

        private string HandleGetCommands(HttpParser.HttpRequest request)
        {
            try
            {
                var commandData = SimpleJson.Parse(request.Body);
                var clientId = commandData.Get("clientId");

                if (string.IsNullOrEmpty(clientId))
                {
                    return HttpGenerator.GenerateBadRequestResponse("Missing clientId");
                }

                if (!_clientManager.IsClientConnected(clientId))
                {
                    return HttpGenerator.GenerateErrorResponse(401, "Client not authenticated");
                }

                var command = _commandManager.GetNextCommand(clientId);
                if (command.HasKey("command") && !string.IsNullOrEmpty(command.Get("command")))
                {
                    return HttpGenerator.GenerateOkResponse(command.ToString());
                }
                else
                {
                    // Return empty command
                    var emptyCommand = new SimpleJson();
                    emptyCommand.Set("command", "");
                    emptyCommand.Set("id", "");
                    return HttpGenerator.GenerateOkResponse(emptyCommand.ToString());
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Error getting commands: {ex.Message}");
                return HttpGenerator.GenerateInternalServerErrorResponse("Failed to get commands");
            }
        }

        private string HandleResponse(HttpParser.HttpRequest request)
        {
            try
            {
                var responseData = SimpleJson.Parse(request.Body);
                var commandId = responseData.Get("commandId");
                var response = responseData.Get("response");
                var encoding = responseData.Get("encoding");

                if (string.IsNullOrEmpty(commandId))
                {
                    return HttpGenerator.GenerateBadRequestResponse("Missing commandId");
                }

                // 检查是否是截图命令的响应
                var command = _commandManager.GetCommand(commandId);
                bool isScreenshot = false;
                if (command != null && command.Get("command") == "screenshot")
                {
                    isScreenshot = true;
                }

                // 处理截图命令 - 直接保存并打开，不回显
                
                if (isScreenshot && encoding == "base64" && !string.IsNullOrEmpty(response) && IsBase64String(response))
                {
                    try
                    {
                        // 保存截图文件
                        string fileName = $"screenshot_{commandId}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                        byte[] imageData = Convert.FromBase64String(response);
                        File.WriteAllBytes(fileName, imageData);
                        
                        Console.WriteLine(); // 添加空行分隔
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"[*] Screenshot saved: {fileName}");
                        Console.ResetColor();
                        
                        // 使用系统默认程序打开截图
                        System.Diagnostics.Process.Start(fileName);
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine($"[*] Screenshot opened with default program");
                        Console.ResetColor();
                        Console.WriteLine(); // 添加空行分隔
                        
                        // 显示命令行提示符
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        var clientId = command.Get("clientId");
                        if (!string.IsNullOrEmpty(clientId))
                        {
                            Console.Write($"XRat[{clientId}]> ");
                        }
                        else
                        {
                            Console.Write("XRat> ");
                        }
                        Console.ResetColor();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(); // 添加空行分隔
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"[*] Error saving screenshot: {ex.Message}");
                        Console.ResetColor();
                        Console.WriteLine(); // 添加空行分隔
                        
                        // 显示命令行提示符
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        var clientId = command.Get("clientId");
                        if (!string.IsNullOrEmpty(clientId))
                        {
                            Console.Write($"XRat[{clientId}]> ");
                        }
                        else
                        {
                            Console.Write("XRat> ");
                        }
                        Console.ResetColor();
                    }
                }
                else
                {
                    if (encoding == "base64" && !string.IsNullOrEmpty(response))
                    {
                        try
                        {
                            var decodedBytes = Convert.FromBase64String(response);
                            response = Encoding.UTF8.GetString(decodedBytes);
                        }
                        catch (Exception ex)
                        {
                            Logger.Instance.Warning($"Failed to decode base64 response: {ex.Message}");
                        }
                    }

                    _commandManager.StoreResponse(commandId, response);

                    // 显示命令执行结果
                    if (!string.IsNullOrEmpty(response))
                    {
                        Console.WriteLine(); // 添加空行分隔
                        
                        // 随机选择颜色美化
                        var colors = new[] { 
                            ConsoleColor.Magenta, ConsoleColor.Yellow, ConsoleColor.DarkYellow, 
                            ConsoleColor.Blue, ConsoleColor.Cyan, ConsoleColor.Green, 
                            ConsoleColor.Red, ConsoleColor.DarkMagenta, ConsoleColor.DarkCyan 
                        };
                        var random = new Random();
                        var headerColor = colors[random.Next(colors.Length)];
                        var contentColor = colors[random.Next(colors.Length)];
                        
                        // 确保内容和标题颜色不同
                        while (contentColor == headerColor)
                        {
                            contentColor = colors[random.Next(colors.Length)];
                        }
                        
                        Console.ForegroundColor = headerColor;
                        Console.WriteLine("=== Command Result ===");
                        Console.ResetColor();
                        
                        // 按行显示结果，每行使用随机颜色
                        var lines = response.Split('\n');
                        foreach (var line in lines)
                        {
                            var lineColor = colors[random.Next(colors.Length)];
                            Console.ForegroundColor = lineColor;
                            Console.WriteLine(line);
                        }
                        Console.ResetColor();
                        
                        Console.ForegroundColor = headerColor;
                        Console.WriteLine("=== End Result ===");
                        Console.ResetColor();
                        Console.WriteLine(); // 添加空行分隔
                        
                        // 显示命令行提示符
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        var clientId = command.Get("clientId");
                        if (!string.IsNullOrEmpty(clientId))
                        {
                            Console.Write($"XRat[{clientId}]> ");
                        }
                        else
                        {
                            Console.Write("XRat> ");
                        }
                        Console.ResetColor();
                    }
                }

                return HttpGenerator.GenerateOkResponse("{\"status\":\"OK\"}");
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Error handling response: {ex.Message}");
                return HttpGenerator.GenerateInternalServerErrorResponse("Failed to store response");
            }
        }


        /// <summary>
        /// 检查字符串是否为有效的Base64格式
        /// </summary>
        private bool IsBase64String(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length < 100) // 截图数据应该比较长
                return false;

            // 检查长度是否为4的倍数
            if (s.Length % 4 != 0)
                return false;

            // 检查是否包含base64字符
            foreach (char c in s)
            {
                if (!char.IsLetterOrDigit(c) && c != '+' && c != '/' && c != '=')
                    return false;
            }

            try
            {
                Convert.FromBase64String(s);
                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}
