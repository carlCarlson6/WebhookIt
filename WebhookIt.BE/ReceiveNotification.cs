using Microsoft.AspNetCore.Mvc;

namespace WebhookIt.BE;

public static class ReceiveNotifications
{
    public static void Map(WebApplication app) => app
        .Map("/api/webhook/{webhookId:guid}", Handler);

    private static Task Handler(
        [FromRoute] Guid webhookId,
        [FromServices] WebhookSubscriptions subscriptions,
        HttpContext ctx
    ) => subscriptions.Notify(webhookId, ctx.Request);
}