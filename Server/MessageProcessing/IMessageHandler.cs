namespace Server.MessageProcessing;

public interface IMessageHandler
{
    
    bool CanHandle(string message);

    IReadOnlyCollection<string> Handle(string message);
}
