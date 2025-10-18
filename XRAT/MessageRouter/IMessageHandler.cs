using XRAT.Server.Models;

namespace XRAT.Server.MessageRouter
{
    public interface IMessageHandler
    {
        string MessageType { get; }
        void Handle(BaseMessage message);
    }
}
