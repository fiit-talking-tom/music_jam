using Microsoft.AspNetCore.SignalR;
using MusicJam.Runtime.Extensions;
using MusicJam.Runtime.Storages.BindingsStorage;

namespace MusicJam.Runtime.Middlewares;

public class EnrichBindingHubFilter(ILogger<EnrichBindingHubFilter> logger) : IHubFilter
{
    public async ValueTask<object?> InvokeMethodAsync(
        HubInvocationContext invocationContext,
        Func<HubInvocationContext, ValueTask<object?>> next)
    {
        var httpContext = invocationContext.Context.GetHttpContext();
        if (httpContext is null)
        {
            logger.LogInformation("HttpContext is null");
            return await next(invocationContext);
        }

        var sessionId = httpContext.GetSessionIdOrThrow();
        var bindingsStorage = invocationContext.ServiceProvider.GetRequiredService<IBindingsStorage>();
        var binding = await bindingsStorage.GetBinding(sessionId);
        if (binding is not null)
        {
            logger.LogInformation("Socket Request: Found not null binding and put it in features");
            httpContext.Features.Set(binding);
        }

        return await next(invocationContext);
    }
}
