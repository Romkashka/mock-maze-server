namespace Server.MessageProcessing;

public class MessageProcessor
{
    private readonly IEnumerable<IMessageHandler> _handlers;

    public MessageProcessor(IEnumerable<IMessageHandler> handlers)
    {
        _handlers = handlers ?? throw new ArgumentNullException(nameof(handlers));
    }

    public IReadOnlyCollection<string> Process(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException("Message cannot be null or empty", nameof(message));
        }

        // Проходим по цепочке обработчиков, пока не найдем подходящий
        foreach (var handler in _handlers)
        {
            if (handler.CanHandle(message))
            {
                return handler.Handle(message);
            }
        }

        // Если ни один обработчик не подошел, возвращаем ошибку
        throw new InvalidOperationException($"No handler found for message: {message}");
    }
}
