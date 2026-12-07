using Microsoft.AspNetCore.SignalR;
using MusicJam.Runtime.Extensions;
using MusicJam.Runtime.Storages.BindingsStorage;

namespace MusicJam.Runtime.Middlewares;

public class EnrichBindingHubFilter : IHubFilter
{
    public async ValueTask<object?> InvokeMethodAsync(
        HubInvocationContext invocationContext,
        Func<HubInvocationContext, ValueTask<object?>> next)
    {
        var httpContext = invocationContext.Context.GetHttpContext();
        if (httpContext is null)
        {
            return await next(invocationContext);
        }

        var sessionId = httpContext.GetSessionIdOrThrow();
        var logger = invocationContext.ServiceProvider.GetRequiredService<ILogger<EnrichBindingHubFilter>>();
        logger.LogInformation("EnrichBindingHubFilter: SessionId={SessionId}, Method={Method}", 
            sessionId, invocationContext.HubMethodName);

        var bindingsStorage = invocationContext.ServiceProvider.GetRequiredService<IBindingsStorage>();

        var binding = await bindingsStorage.GetBinding(sessionId);
        if (binding is not null)
        {
            logger.LogInformation("EnrichBindingHubFilter: Binding найден. GameId={GameId}, Connections={Count}", 
                binding.GameId, binding.Connections.Count);
            httpContext.Features.Set(binding);
        }
        else
        {
            logger.LogWarning("EnrichBindingHubFilter: Binding НЕ найден для SessionId={SessionId}", sessionId);
        }

        return await next(invocationContext);
    }
}
