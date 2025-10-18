using System;
using System.Collections.Generic;
using XRAT.Server.Models;

namespace XRAT.Server.MessageRouter
{
    public class MessageRouter
    {
        private readonly Dictionary<string, IMessageHandler> _handlers = new Dictionary<string, IMessageHandler>();

        public void RegisterHandler(IMessageHandler handler)
        {
            _handlers[handler.MessageType] = handler;
        }

        public void RouteMessage(BaseMessage message)
        {
            if (_handlers.ContainsKey(message.MessageType))
            {
                _handlers[message.MessageType].Handle(message);
            }
            else
            {
                Logger.Instance.Warning($"No handler found for message type: {message.MessageType}");
            }
        }

        public BaseMessage ParseMessage(string data)
        {
            var parts = data.Split('|');
            if (parts.Length < 2) return null;

            var messageType = parts[0];
            var clientId = parts[1];

            BaseMessage message = null;
            switch (messageType)
            {
                case "register":
                    message = new RegisterMessage();
                    break;
                case "heartbeat":
                    message = new HeartbeatMessage();
                    break;
                case "command":
                    message = new CommandMessage();
                    break;
                case "result":
                    message = new ResultMessage();
                    break;
                case "screenshot":
                    message = new ScreenshotMessage();
                    break;
            }

            if (message != null)
            {
                message.Deserialize(data);
            }

            return message;
        }
    }
}
