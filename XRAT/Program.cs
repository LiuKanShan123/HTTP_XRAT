using System;
using System.Threading.Tasks;
using XRAT.Server;

namespace XRAT
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // Initialize logging system
            Logger.Instance.SetLogFile("xrat_server.log");
            Logger.Instance.SetMinLevel(LogLevel.Info);
            Logger.Instance.SetConsoleOutput(true);
            
            Logger.Instance.Info("XRat Server 2.0 starting...");
            
            // Get server instance and start
            var server = Server.Server.Instance;
            server.SetMaxThreads(10);
            
            if (!await server.StartAsync())
            {
                Logger.Instance.Error("Failed to start server");
                return;
            }
            
            Logger.Instance.Info("XRat Server 2.0 stopped");
        }
    }
}
