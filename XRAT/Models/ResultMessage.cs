using System;

namespace XRAT.Server.Models
{
    public class ResultMessage : BaseMessage
    {
        public string Command { get; set; }
        public string Result { get; set; }

        public ResultMessage()
        {
            MessageType = "result";
        }

        public override string Serialize()
        {
            return $"{MessageType}|{ClientId}|{Command}|{Result}";
        }

        public override void Deserialize(string data)
        {
            var parts = data.Split('|');
            if (parts.Length >= 4)
            {
                MessageType = parts[0];
                ClientId = parts[1];
                Command = parts[2];
                Result = parts[3];
            }
        }
    }
}
