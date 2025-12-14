using Microsoft.AspNetCore.Mvc;

namespace WebhookIt.BE;

public static class SubscribeToRequests
{
    public static void Map(WebApplication app) => app
        .MapGet("/api/webhook/{webhookId:guid}/subscribe", Handle);

    private static Task Handle(
        [FromRoute] Guid webhookId,
        [FromServices] WebhookSubscriptions subscriptions,
        HttpContext ctx)
    {
        subscriptions.Add(webhookId, ctx);

        while (!ctx.RequestAborted.IsCancellationRequested)
        {
            var k = 1;
        }
        
        subscriptions.Remove(webhookId);
        
        return Task.CompletedTask;
    }
}