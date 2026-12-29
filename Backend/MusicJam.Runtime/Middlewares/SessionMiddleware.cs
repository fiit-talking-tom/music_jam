using MusicJam.Runtime.Constants;
using MusicJam.Runtime.Hubs;
using MusicJam.Runtime.Storages.SessionsStorage;
using Shared.Auth;

namespace MusicJam.Runtime.Middlewares;

public sealed class SessionMiddleware(
    RequestDelegate next,
    ISessionsStorage sessionsStorage,
    ILogger<SessionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (TryGetSessionIdFromCookie(context, out var sessionId))
        {
            logger.LogInformation("Found sessionId in cookies. Skip create sessionId stage");
            context.Items[SessionCookie.Name] = sessionId;
            await next(context);
            return;
        }

        if (IsHubRequest(context.Request.Path))
        {
            await next(context);
            return;
        }

        sessionId = await GetOrCreateSessionId(context);

        context.Items[SessionCookie.Name] = sessionId;
        SetSessionIdCookie(context, sessionId);

        await next(context);
    }

    private async Task<Guid> GetOrCreateSessionId(HttpContext context)
    {
        var userId = context.User.GetUserIdOrDefault();
        if (userId is null)
        {
            logger.LogInformation("User not found");
            return Guid.NewGuid();
        }

        Guid sessionId;

        var existingSessionId = await sessionsStorage.GetSessionId(userId.Value);
        if (existingSessionId is not null)
        {
            logger.LogInformation("Existing session restored by userId");
            sessionId = existingSessionId.Value;
        }
        else
        {
            logger.LogInformation("New session created for authenticated user");
            sessionId = Guid.NewGuid();
        }

        await sessionsStorage.AddOrUpdate(userId.Value, sessionId);
        return sessionId;
    }

    private static bool TryGetSessionIdFromCookie(HttpContext context, out Guid sessionId)
    {
        return Guid.TryParse(context.Request.Cookies[SessionCookie.Name], out sessionId);
    }

    private static bool IsHubRequest(PathString path) => path.StartsWithSegments(GameHub.Path);

    private static void SetSessionIdCookie(HttpContext context, Guid sessionId)
    {
        context.Response.Cookies.Append(SessionCookie.Name, sessionId.ToString(), new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/api/runtime",
            MaxAge = TimeSpan.FromHours(12)
        });
    }
}
