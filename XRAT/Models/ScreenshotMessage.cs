using System;

namespace XRAT.Server.Models
{
    public class ScreenshotMessage : BaseMessage
    {
        public string ScreenshotData { get; set; }

        public ScreenshotMessage()
        {
            MessageType = "screenshot";
        }

        public override string Serialize()
        {
            return $"{MessageType}|{ClientId}|{ScreenshotData}";
        }

        public override void Deserialize(string data)
        {
            var parts = data.Split('|');
            if (parts.Length >= 3)
            {
                MessageType = parts[0];
                ClientId = parts[1];
                ScreenshotData = parts[2];
            }
        }
    }
}
