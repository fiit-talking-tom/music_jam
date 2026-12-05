using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.SignalR;
using MusicJam.Runtime.Models;
using Shared.Auth;

namespace MusicJam.Runtime.Extensions;

public static class HubCallerContextExtensions
{
    public static Guid GetSessionIdOrThrow(this HubCallerContext context)
        => context.ThrowIfHttpContextIsNull().GetSessionIdOrThrow();

    public static Binding? GetBindingOrDefault(this HubCallerContext context)
        => context.ThrowIfHttpContextIsNull().GetBindingOrDefault();

    public static Guid? GetUserIdOrDefault(this HubCallerContext context)
        => context.User?.GetUserIdOrDefault() ?? null;

    public static bool TryGetBindingByGameId(
        this HubCallerContext context,
        Guid gameId,
        [NotNullWhen(true)] out Binding? binding)
    {
        var httpContext = context.ThrowIfHttpContextIsNull();
        if (httpContext.TryGetBindingByGameId(gameId, out var current))
        {
            binding = current;
            return true;
        }

        binding = null;
        return false;
    }

    public static bool IsValidBindingByGameId(this HubCallerContext context, Guid gameId)
        => context.ThrowIfHttpContextIsNull().IsValidBindingByGameId(gameId);

    private static HttpContext ThrowIfHttpContextIsNull(this HubCallerContext context) =>
        context.GetHttpContext()
        ?? throw new InvalidOperationException("HttpContext недоступен");
}
