using System.Text.Json;

namespace WebhookIt.BE;

public class WebhookSubscriptions(ILogger<WebhookSubscriptions> logger)
{
    private readonly Dictionary<Guid, HttpContext> _subscriptions = new();
    
    public void Add(Guid webhookId, HttpContext ctx)
    {
        logger.LogInformation("New subscription for webhookId {webhookId}", webhookId);
        
        ctx.Response.Headers.ContentType = "text/event-stream";
        ctx.Response.Headers.CacheControl = "no-cache";
        ctx.Response.Headers.Connection = "keep-alive";
        ctx.Response.Headers.AccessControlAllowOrigin = "*";
        
        _subscriptions[webhookId] = ctx;
    }

    public void Remove(Guid webhookId) => _subscriptions.Remove(webhookId);

    public async Task Notify(Guid webhookId, HttpRequest request)
    {
        var found = _subscriptions.TryGetValue(webhookId, out var httpCtx);
        if (!found || httpCtx is null)
        {
            logger.LogWarning("No subscription found for webhookId {webhookId}", webhookId);
            return;
        }

        var requestBody = await new StreamReader(request.Body).ReadToEndAsync();
        var notification = new Notification(request.Method, requestBody);
        
        await httpCtx.Response.WriteAsync("data: ");
        await JsonSerializer.SerializeAsync(httpCtx.Response.Body, notification);
        await httpCtx.Response.WriteAsync("\n\n");
        await httpCtx.Response.Body.FlushAsync();
    }
}

public record Notification(string Method, string Body);
