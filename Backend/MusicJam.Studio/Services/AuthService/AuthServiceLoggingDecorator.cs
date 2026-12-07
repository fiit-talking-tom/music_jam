using MusicJam.Studio.Models;
using System.Diagnostics;
using MusicJam.Studio.Requests.Auth;
using MusicJam.Studio.Responses.Users;
using Shared;
using Shared.Telemetry;

namespace MusicJam.Studio.Services.AuthService;

internal class AuthServiceLoggingDecorator(
    IAuthService authService,
    ILogger<AuthServiceLoggingDecorator> logger) : IAuthService
{
    public async Task<Result<AuthTokens, IAuthService.AuthError>> Login(LoginRequest request)
    {
        using var activity = StudioActivitySource.Source.StartActivity($"{StudioActivitySource.Name}.{StudioActivitySource.Activity.AuthServiceActivity.Login}");
        
        logger.LogInformation(
            "Start login user with email = {Email}",
            request.Email);

        var loginResult = await authService.Login(request);
        if (loginResult.TryGetFault(out var error, out _))
        {
            activity?.SetStatus(ActivityStatusCode.Error, error.ToString());
            logger.LogInformation(
                "Login user with email = {Email} finished with fault = {StatusCode}",
                request.Email,
                error);

            return error;
        }

        logger.LogInformation(
            "Login user with email = {Email} finished successfully",
            request.Email);

        return loginResult;
    }

    public async Task<Result<AuthTokens, IAuthService.AuthError>> Register(RegisterRequest request)
    {
        using var activity = StudioActivitySource.Source.StartActivity($"{StudioActivitySource.Name}.{StudioActivitySource.Activity.AuthServiceActivity.Register}");
        
        logger.LogInformation(
            "Start register user with email = {Email}",
            request.Email);

        var loginResult = await authService.Register(request);
        if (loginResult.TryGetFault(out var error, out _))
        {
            activity?.SetStatus(ActivityStatusCode.Error, error.ToString());
            logger.LogInformation(
                "Register user with email = {Email} finished with fault = {StatusCode}",
                request.Email,
                error);

            return error;
        }

        logger.LogInformation(
            "Register user with email = {Email} finished successfully",
            request.Email);

        return loginResult;
    }

    public async Task<Result<AuthTokens, IAuthService.AuthError>> Refresh(string refreshToken)
    {
       return await authService.Refresh(refreshToken);
    }

    public async Task<Result<AuthTokens>> Logout(string refreshToken)
    {
        logger.LogInformation(
            "Logout current user");

        var result = await authService.Logout(refreshToken);

        logger.LogInformation(
            "Logout  finished successfully");

        return result;
    }

    public async Task<Result<CurrentUserResponse, IAuthService.AuthError>> GetCurrentUser(Guid userId)
    {
        logger.LogInformation(
            "Get current user. UserId: {UserId}",
            userId);

        var result = await authService.GetCurrentUser(userId);
        if (result.TryGetFault(out var error, out var currentUserResponse))
        {
            logger.LogWarning(
                "Get user with userId = {UserId} finished with fault = {StatusCode}",
                userId,
                error);

            return error;
        }

        logger.LogInformation(
            "Get user with userId = {UserId} finished successfully",
            userId);

        return currentUserResponse;
    }
}
