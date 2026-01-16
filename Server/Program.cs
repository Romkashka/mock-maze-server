using Server.MessageProcessing;
using Server.MessageProcessing.Handlers;
using Server.Services;

namespace Server;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Настройка CORS для работы с веб-сайтом
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        // Добавляем контроллеры
        builder.Services.AddControllers();

        // Добавляем Swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "WebSocket Server API",
                Version = "v1",
                Description = "API для отправки сообщений через WebSocket"
            });
        });

        builder.Services.AddSingleton<SessionMessageFactory>();

        // Регистрация обработчиков сообщений
        builder.Services.AddSingleton<IMessageHandler, PlayerMovementMessageHandler>();
        builder.Services.AddSingleton<IMessageHandler, CreateGameMessageHandler>();
        builder.Services.AddSingleton<IMessageHandler, GameSessionRequestMessageHandler>();

        // Регистрация MessageProcessor с цепочкой обработчиков
        builder.Services.AddSingleton<MessageProcessor>(serviceProvider =>
        {
            var handlers = serviceProvider.GetServices<IMessageHandler>();
            return new MessageProcessor(handlers);
        });

        // Регистрация сервисов
        builder.Services.AddSingleton<WebSocketConnectionManager>();
        builder.Services.AddSingleton<WebSocketHandler>();
        
        builder.Services.AddSingleton<MazeGenerator>();
        builder.Services.AddSingleton<SessionRepository>();
        
        builder.Services.AddSingleton<MessageSender>();

        var app = builder.Build();

        // Настройка Swagger
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "WebSocket Server API v1");
            });
        }

        // Включаем WebSocket middleware (должен быть перед UseCors)
        app.UseWebSockets();

        app.UseCors();

        var webSocketHandler = app.Services.GetRequiredService<WebSocketHandler>();

        // WebSocket endpoint
        app.Map("/ws", async context =>
        {
            if (context.WebSockets.IsWebSocketRequest)
            {
                var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                await webSocketHandler.HandleAsync(webSocket);
            }
            else
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("This endpoint requires WebSocket connection");
            }
        });
        
        var sessionRepository = app.Services.GetRequiredService<SessionRepository>();
        sessionRepository.AddSession();

        // Используем контроллеры
        app.MapControllers();

        app.Run();
    }
}
