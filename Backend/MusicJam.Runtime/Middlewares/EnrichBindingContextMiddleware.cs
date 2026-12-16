using MusicJam.Runtime.Extensions;
using MusicJam.Runtime.Storages.BindingsStorage;

namespace MusicJam.Runtime.Middlewares;

public class EnrichBindingContextMiddleware(
    RequestDelegate next,
    ILogger<EnrichBindingContextMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context, IBindingsStorage bindingsStorage)
    {
        var sessionId = context.GetSessionIdOrThrow();
        var binding = await bindingsStorage.GetBinding(sessionId);
        if (binding is not null)
        {
            logger.LogInformation("HTTP Request: Found not null binding and put it in features");
            context.Features.Set(binding);
        }

        await next(context);
    }
}
