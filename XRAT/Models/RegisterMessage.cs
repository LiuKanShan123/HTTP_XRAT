using System;

namespace XRAT.Server.Models
{
    public class RegisterMessage : BaseMessage
    {
        public string IP { get; set; }
        public string ComputerName { get; set; }
        public string OS { get; set; }

        public RegisterMessage()
        {
            MessageType = "register";
        }

        public override string Serialize()
        {
            return $"{MessageType}|{ClientId}|{IP}|{ComputerName}|{OS}";
        }

        public override void Deserialize(string data)
        {
            var parts = data.Split('|');
            if (parts.Length >= 5)
            {
                MessageType = parts[0];
                ClientId = parts[1];
                IP = parts[2];
                ComputerName = parts[3];
                OS = parts[4];
            }
        }
    }
}
