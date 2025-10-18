using System;

namespace XRAT.Server.Models
{
    public class HeartbeatMessage : BaseMessage
    {
        public HeartbeatMessage()
        {
            MessageType = "heartbeat";
        }

        public override string Serialize()
        {
            return $"{MessageType}|{ClientId}";
        }

        public override void Deserialize(string data)
        {
            var parts = data.Split('|');
            if (parts.Length >= 2)
            {
                MessageType = parts[0];
                ClientId = parts[1];
            }
        }
    }
}
