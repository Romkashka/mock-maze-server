using System.Text.Json;

namespace Server.MessageProcessing;

public abstract class BaseMessageHandler(ILogger<BaseMessageHandler> logger) : IMessageHandler
{
    protected readonly ILogger<BaseMessageHandler> Logger = logger;

    public abstract string MessageType { get; }

    public virtual bool CanHandle(string message)
    {
        return message.Contains($"\"MessageType\":\"{MessageType}\"");
    }

    /// <summary>
    /// Абстрактный метод для обработки сообщения
    /// </summary>
    public IReadOnlyCollection<string> Handle(string message)
    {
        Logger.LogInformation($"Handling message: {message}");
        
        return HandleInternal(message);
    }

    protected abstract IReadOnlyCollection<string> HandleInternal(string message);
}
