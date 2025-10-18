using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace XRAT.Server
{
    public class ClientManager
    {
        private readonly Dictionary<string, ClientInfo> _clients = new Dictionary<string, ClientInfo>();
        private readonly ReaderWriterLockSlim _clientsLock = new ReaderWriterLockSlim();
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        private Task _heartbeatTask;
        private Action<string> _onClientTimeout;

        public ClientManager()
        {
        }

        public bool AddClient(string clientId, string ip, string sessionToken = "")
        {
            try
            {
                _clientsLock.EnterWriteLock();
                
                var client = new ClientInfo(clientId, ip, sessionToken)
                {
                    Connected = true,
                    Authenticated = true,
                    LastSeen = DateTime.Now
                };

                _clients[clientId] = client;
                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Failed to add client {clientId}: {ex.Message}");
                return false;
            }
            finally
            {
                _clientsLock.ExitWriteLock();
            }
        }

        public bool RemoveClient(string clientId)
        {
            try
            {
                _clientsLock.EnterWriteLock();
                var removed = _clients.Remove(clientId);
                if (removed)
                {
                    Logger.Instance.Info($"Client removed: {clientId}");
                }
                return removed;
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Failed to remove client {clientId}: {ex.Message}");
                return false;
            }
            finally
            {
                _clientsLock.ExitWriteLock();
            }
        }

        public bool UpdateClientHeartbeat(string clientId)
        {
            try
            {
                _clientsLock.EnterWriteLock();
                if (_clients.TryGetValue(clientId, out var client))
                {
                    client.LastSeen = DateTime.Now;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Failed to update heartbeat for client {clientId}: {ex.Message}");
                return false;
            }
            finally
            {
                _clientsLock.ExitWriteLock();
            }
        }

        public bool IsClientConnected(string clientId)
        {
            try
            {
                _clientsLock.EnterReadLock();
                return _clients.TryGetValue(clientId, out var client) && client.Connected;
            }
            finally
            {
                _clientsLock.ExitReadLock();
            }
        }

        public List<ClientInfo> GetConnectedClients()
        {
            try
            {
                _clientsLock.EnterReadLock();
                return _clients.Values.Where(c => c.Connected).ToList();
            }
            finally
            {
                _clientsLock.ExitReadLock();
            }
        }

        public ClientInfo GetClient(string clientId)
        {
            try
            {
                _clientsLock.EnterReadLock();
                return _clients.TryGetValue(clientId, out var client) ? client : null;
            }
            finally
            {
                _clientsLock.ExitReadLock();
            }
        }

        public void StartHeartbeatMonitor()
        {
            _heartbeatTask = Task.Run(HeartbeatMonitor, _cancellationTokenSource.Token);
        }

        public void StopHeartbeatMonitor()
        {
            _cancellationTokenSource.Cancel();
            _heartbeatTask?.Wait(5000); // Wait up to 5 seconds
            Logger.Instance.Info("Heartbeat monitor stopped");
        }

        public void SetOnClientTimeout(Action<string> callback)
        {
            _onClientTimeout = callback;
        }

        private async Task HeartbeatMonitor()
        {
            while (!_cancellationTokenSource.Token.IsCancellationRequested)
            {
                try
                {
                    var timeoutClients = new List<string>();
                    
                    _clientsLock.EnterReadLock();
                    var clients = _clients.ToList();
                    _clientsLock.ExitReadLock();

                    foreach (var kvp in clients)
                    {
                        var client = kvp.Value;
                        var timeSinceLastSeen = DateTime.Now - client.LastSeen;
                        
                        if (timeSinceLastSeen.TotalSeconds > 10) // 10 seconds timeout
                        {
                            timeoutClients.Add(kvp.Key);
                        }
                    }

                    // Remove timeout clients
                    foreach (var clientId in timeoutClients)
                    {
                        RemoveClient(clientId);
                        _onClientTimeout?.Invoke(clientId);
                    }

                    await Task.Delay(2000, _cancellationTokenSource.Token); // Check every 2 seconds
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Logger.Instance.Error($"Error in heartbeat monitor: {ex.Message}");
                    await Task.Delay(2000, _cancellationTokenSource.Token);
                }
            }
        }

        public void Cleanup()
        {
            StopHeartbeatMonitor();
            _cancellationTokenSource?.Dispose();
            _clientsLock?.Dispose();
        }
    }
}
