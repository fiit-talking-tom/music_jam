using MusicJam.Runtime.Extensions;
using MusicJam.Runtime.Storages.BindingsStorage;

namespace MusicJam.Runtime.Middlewares;

public class EnrichBindingContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IBindingsStorage bindingsStorage)
    {
        var sessionId = context.GetSessionIdOrThrow();

      
        
        var binding = await bindingsStorage.GetBinding(sessionId);
        Console.WriteLine($"SessionId: {sessionId}");
        Console.WriteLine($"Binding: {binding?.GameId.ToString() ?? "NULL"}");
        Console.WriteLine($"Path: {context.Request.Path}");
        if (binding is not null)
        {
            context.Features.Set(binding);
        }

        await next(context);
    }
}
