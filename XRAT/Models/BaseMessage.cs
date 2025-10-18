using System;

namespace XRAT.Server.Models
{
    public abstract class BaseMessage
    {
        public string MessageType { get; set; }
        public string ClientId { get; set; }
        public DateTime Timestamp { get; set; }

        protected BaseMessage()
        {
            Timestamp = DateTime.Now;
        }

        public abstract string Serialize();
        public abstract void Deserialize(string data);
    }
}
