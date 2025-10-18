using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using XRAT.Server.UI;

namespace XRAT.Server
{
    public class Server
    {
        private static readonly Lazy<Server> _instance = new Lazy<Server>(() => new Server());
        public static Server Instance => _instance.Value;

        private TcpListener _listener;
        private bool _running;
        private int _maxThreads = 10;
        private readonly ClientManager _clientManager;
        private readonly CommandManager _commandManager;
        private readonly Configuration _config;
        private readonly RequestHandler _requestHandler;
        private readonly CommandLineInterface _cli;

        private Server()
        {
            _config = new Configuration();
            _clientManager = new ClientManager();
            _commandManager = new CommandManager();
            _requestHandler = new RequestHandler(_clientManager, _commandManager, _config);
            _cli = new CommandLineInterface(_clientManager, _commandManager);

            _clientManager.SetOnClientTimeout(OnClientTimeout);
        }

        public void SetMaxThreads(int maxThreads)
        {
            _maxThreads = Math.Max(1, maxThreads);
        }

        public async Task<bool> StartAsync()
        {
            try
            {
                // 优化控制台显示
                Console.CursorVisible = true;
                Console.OutputEncoding = Encoding.UTF8;
                Console.InputEncoding = Encoding.UTF8;
                
                ShowLogo();

                var serverIP = _config.ServerIP;
                var serverPort = _config.ServerPort;

                _listener = new TcpListener(IPAddress.Parse(serverIP), serverPort);
                _listener.Start();

                Console.WriteLine();
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] Server started on {serverIP}:{serverPort}");
                Console.ResetColor();

                _running = true;
                _clientManager.StartHeartbeatMonitor();

                // Start listening for connections
                _ = Task.Run(ListenForConnections);

                // Start command line interface
                _cli.Start();

                // Keep server running
                while (_running)
                {
                    await Task.Delay(1000);
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Failed to start server: {ex.Message}");
                return false;
            }
        }

        public void Stop()
        {
            _running = false;
            _listener?.Stop();
            _clientManager.StopHeartbeatMonitor();
            _cli.Stop();
        }

        private async Task ListenForConnections()
        {
            while (_running)
            {
                try
                {
                    var tcpClient = await _listener.AcceptTcpClientAsync();
                    _ = Task.Run(() => HandleClient(tcpClient));
                }
                catch (ObjectDisposedException)
                {
                    // Server was stopped
                    break;
                }
                catch (Exception ex)
                {
                    Logger.Instance.Error($"Error accepting connection: {ex.Message}");
                }
            }
        }

        private async Task HandleClient(TcpClient tcpClient)
        {
            try
            {
                var clientIP = ((IPEndPoint)tcpClient.Client.RemoteEndPoint)?.Address.ToString() ?? "unknown";

                using (var stream = tcpClient.GetStream())
                {
                    var buffer = new byte[16384];
                    var request = new StringBuilder();
                    var bytesRead = 0;

                    // Set timeout
                    tcpClient.ReceiveTimeout = 10000;
                    tcpClient.SendTimeout = 10000;

                    // Read complete HTTP request
                    while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        var chunk = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        request.Append(chunk);

                        // Check if reading is complete
                        var requestStr = request.ToString();
                        var headerEnd = requestStr.IndexOf("\r\n\r\n");
                        if (headerEnd >= 0)
                        {
                            var headers = requestStr.Substring(0, headerEnd);
                            var contentLengthPos = headers.IndexOf("Content-Length:");
                            if (contentLengthPos >= 0)
                            {
                                var colonPos = headers.IndexOf(":", contentLengthPos);
                                var endPos = headers.IndexOf("\r\n", colonPos);
                                if (colonPos >= 0 && endPos >= 0)
                                {
                                    var lengthStr = headers.Substring(colonPos + 1, endPos - colonPos - 1).Trim();
                                    if (int.TryParse(lengthStr, out var contentLength))
                                    {
                                        var bodyStart = headerEnd + 4;
                                        if (requestStr.Length - bodyStart >= contentLength)
                                        {
                                            break;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                break;
                            }
                        }
                    }

                    if (request.Length > 0)
                    {
                        var httpRequest = HttpParser.ParseRequest(request.ToString());
                        var response = _requestHandler.HandleRequest(httpRequest, clientIP);
                        var responseBytes = Encoding.UTF8.GetBytes(response);
                        await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Error handling client: {ex.Message}");
            }
            finally
            {
                tcpClient?.Close();
            }
        }

        private void ShowLogo()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("____  ___   __________    ________________");
            
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\\   \\/  /   \\______   \\  /  _  \\__    ___/");
            
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(" \\     /     |       _/ /  /_\\  \\|    |   ");
            
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(" /     \\     |    |   \\/    |    \\    |   ");
            
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("/___/\\  \\    |____|_  /\\____|__  /____|   ");
            
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("      \\_/           \\/         \\/         ");
            
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("\t\t\t   v ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("2.0.0");
            
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Multi-Client HTTP RAT Server");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(" >> ");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("XRat");
            Console.ResetColor();
        }

        private void GetServerConfig()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("=== Server Configuration ===");
            Console.ResetColor();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Configuration loaded from ip.ini");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Server will bind to: ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(_config.ServerIP);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(":");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(_config.ServerPort.ToString());
            Console.WriteLine();
            Console.ResetColor();
        }




        private void OnClientTimeout(string clientId)
        {
            Console.WriteLine();
            // 使用彩色显示客户端超时信息
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[*] Client {clientId} timed out");
            Console.ResetColor();
            Console.WriteLine();
            
            // 显示命令行提示符
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("XRat> ");
            Console.ResetColor();
        }

        private string GetMemoryUsage()
        {
            try
            {
                var process = System.Diagnostics.Process.GetCurrentProcess();
                var workingSetMB = process.WorkingSet64 / (1024 * 1024);
                var peakWorkingSetMB = process.PeakWorkingSet64 / (1024 * 1024);
                return $"Server Memory: {workingSetMB}MB (Peak: {peakWorkingSetMB}MB)";
            }
            catch
            {
                return "Server Memory: Unable to get memory info";
            }
        }
    }
}
