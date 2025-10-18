using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace XRAT.Server
{
    public class CommandManager
    {
        private readonly Dictionary<string, List<SimpleJson>> _clientCommands = new Dictionary<string, List<SimpleJson>>();
        private readonly Dictionary<string, string> _clientResponses = new Dictionary<string, string>();
        private readonly Dictionary<string, SimpleJson> _commandCache = new Dictionary<string, SimpleJson>();
        private readonly object _commandsLock = new object();
        private readonly object _responseLock = new object();
        private readonly object _cacheLock = new object();

        public CommandManager()
        {
        }

        public void AddCommand(string clientId, SimpleJson command)
        {
            lock (_commandsLock)
            {
                if (!_clientCommands.ContainsKey(clientId))
                {
                    _clientCommands[clientId] = new List<SimpleJson>();
                }
                _clientCommands[clientId].Add(command);
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] Command added for client {clientId}: {command.Get("command")}");
                Console.ResetColor();
            }
            
            // 缓存命令以便后续查找
            var commandId = command.Get("id");
            if (!string.IsNullOrEmpty(commandId))
            {
                lock (_cacheLock)
                {
                    _commandCache[commandId] = command;
                }
            }
        }

        public SimpleJson GetNextCommand(string clientId)
        {
            lock (_commandsLock)
            {
                if (!_clientCommands.ContainsKey(clientId) || _clientCommands[clientId].Count == 0)
                {
                    return new SimpleJson(); // Return empty command
                }

                var command = _clientCommands[clientId][0];
                _clientCommands[clientId].RemoveAt(0);
                return command;
            }
        }

        public void StoreResponse(string commandId, string response)
        {
            lock (_responseLock)
            {
                _clientResponses[commandId] = response;
            }
        }

        public void StoreChunkedResponse(string baseCommandId, int chunkIndex, string chunk, int totalChunks)
        {
            lock (_responseLock)
            {
                var key = $"{baseCommandId}_chunk_{chunkIndex}";
                _clientResponses[key] = chunk;
                
                // Check if all chunks are received
                bool allChunksReceived = true;
                for (int i = 0; i < totalChunks; i++)
                {
                    var chunkKey = $"{baseCommandId}_chunk_{i}";
                    if (!_clientResponses.ContainsKey(chunkKey))
                    {
                        allChunksReceived = false;
                        break;
                    }
                }

                if (allChunksReceived)
                {
                    // Assemble all chunks
                    var assembledResponse = new StringBuilder();
                    for (int i = 0; i < totalChunks; i++)
                    {
                        var chunkKey = $"{baseCommandId}_chunk_{i}";
                        if (_clientResponses.TryGetValue(chunkKey, out var chunkData))
                        {
                            assembledResponse.Append(chunkData);
                            _clientResponses.Remove(chunkKey); // Remove chunk after assembly
                        }
                    }
                    
                    _clientResponses[baseCommandId] = assembledResponse.ToString();
                    Logger.Instance.Info($"Chunked response assembled for command {baseCommandId}");
                }
            }
        }

        public string GetResponse(string commandId)
        {
            lock (_responseLock)
            {
                return _clientResponses.TryGetValue(commandId, out var response) ? response : string.Empty;
            }
        }

        public SimpleJson GetCommand(string commandId)
        {
            lock (_cacheLock)
            {
                return _commandCache.TryGetValue(commandId, out var command) ? command : null;
            }
        }

        public void Cleanup()
        {
            lock (_commandsLock)
            {
                _clientCommands.Clear();
            }

            lock (_responseLock)
            {
                _clientResponses.Clear();
            }
            
            lock (_cacheLock)
            {
                _commandCache.Clear();
            }
        }
    }
}
