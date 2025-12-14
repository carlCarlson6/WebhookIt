using WebhookIt.BE;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<WebhookSubscriptions>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");

app.MapGet("/api/hello", () => "Hello from WebhookIt.App!");

SubscribeToRequests.Map(app);
ReceiveNotifications.Map(app);

app.Run();