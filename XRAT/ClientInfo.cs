using System;

namespace XRAT.Server
{
    public class ClientInfo
    {
        public string ClientId { get; set; }
        public string Name { get; set; }
        public string Ip { get; set; }
        public bool Connected { get; set; }
        public bool Authenticated { get; set; }
        public DateTime LastSeen { get; set; }

        public ClientInfo()
        {
            Connected = false;
            Authenticated = false;
            LastSeen = DateTime.Now;
        }

        public ClientInfo(string clientId, string ip, string sessionToken = "") : this()
        {
            ClientId = clientId;
            Name = $"Client_{clientId}";
            Ip = ip;
        }
    }
}
