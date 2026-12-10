using System.Diagnostics.CodeAnalysis;
using MusicJam.Runtime.Constants;
using MusicJam.Runtime.Models;

namespace MusicJam.Runtime.Extensions;

public static class HttpContextExtensions
{
    public static Guid GetSessionIdOrThrow(this HttpContext context)
    {
        context.Items.TryGetValue(SessionCookie.Name, out var cookieValue);
        if (cookieValue is Guid sessionId)
        {
            return sessionId;
        }

        throw new InvalidOperationException("Отсутствует game.sid");
    }

    public static Binding? GetBindingOrDefault(this HttpContext context)
    {
        return context.Features.Get<Binding>();
    }

    public static bool TryGetBindingByGameId(
        this HttpContext context,
        Guid gameId,
        [NotNullWhen(true)] out Binding? binding)
    {
        var current = context.GetBindingOrDefault();
        if (current is not null && current.GameId == gameId)
        {
            binding = current;
            return true;
        }

        binding = null;
        return false;
    }

    public static bool IsValidBindingByGameId(this HttpContext context, Guid gameId)
    {
        return context.GetBindingOrDefault()?.GameId == gameId;
    }
}