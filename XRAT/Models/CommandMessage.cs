using System;

namespace XRAT.Server.Models
{
    public class CommandMessage : BaseMessage
    {
        public string Command { get; set; }
        public string Parameter { get; set; }

        public CommandMessage()
        {
            MessageType = "command";
        }

        public override string Serialize()
        {
            return $"{MessageType}|{ClientId}|{Command}|{Parameter}";
        }

        public override void Deserialize(string data)
        {
            var parts = data.Split('|');
            if (parts.Length >= 4)
            {
                MessageType = parts[0];
                ClientId = parts[1];
                Command = parts[2];
                Parameter = parts[3];
            }
        }
    }
}
