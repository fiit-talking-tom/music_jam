using System.Diagnostics;
using MusicJam.Studio.Models.Agreements;
using Shared;
using Shared.Telemetry;

namespace MusicJam.Studio.Services.AgreementsService;

public class AgreementsServiceLoggingDecorator(
    IAgreementsService agreementsService,
    ILogger<AgreementsServiceLoggingDecorator> logger) : IAgreementsService
{
    public async Task<Result<Agreement, IAgreementsService.AgreementError>> GetLatestByType(AgreementType type)
    {
        using var activity = StudioActivitySource.Source.StartActivity($"{StudioActivitySource.Name}.{StudioActivitySource.Activity.AgreementServiceActivity.GetLatestByType}");
        
        logger.LogInformation(
            "GetLatestByType with type = {type}",
            type);

        var agreementResult = await agreementsService.GetLatestByType(type);
        if (agreementResult.TryGetFault(out var error, out var agreement))
        {
            activity?.SetStatus(ActivityStatusCode.Error, error.ToString());
            logger.LogInformation(
                "GetLatestByType with type = {type} finished with fault = {StatusCode}",
                type,
                error);
            return error;
        }
        logger.LogInformation(
            "GetLatestByType with type = {type} finished successfully",
            type);

        return agreement;
    }

    public async Task<Result<UserAgreementAcceptance, IAgreementsService.AgreementError>> CreateUserAgreementAcceptance(Guid userId, AgreementType type)
    {
        using var activity = StudioActivitySource.Source.StartActivity($"{StudioActivitySource.Name}.{StudioActivitySource.Activity.AgreementServiceActivity.CreateUserAgreementAcceptance}");
        
        logger.LogInformation(
            "CreateUserAgreementAcceptance with type = {type} with userId = {userId}",
            type,
            userId);

        var agreementResult = await agreementsService.CreateUserAgreementAcceptance(userId, type);
        if (agreementResult.TryGetFault(out var error, out var agreement))
        {
            activity?.SetStatus(ActivityStatusCode.Error, error.ToString());
            logger.LogInformation(
                "CreateUserAgreementAcceptance with type = {type} with userId = {userId} finished with fault = {StatusCode}",
                type,
                userId,
                error);
            return error;
        }
        
        logger.LogInformation(
            "CreateUserAgreementAcceptance with type = {type} with userId = {userId} was successful",
            type,
            userId);

        return agreement;
    }

    public async Task<Result<UserAgreementAcceptance[], IAgreementsService.AgreementError>> CreateUserAgreementAcceptances(Guid userId, AgreementType[] types)
    {
        using var activity = StudioActivitySource.Source.StartActivity($"{StudioActivitySource.Name}.{StudioActivitySource.Activity.AgreementServiceActivity.CreateUserAgreementAcceptances}");
        
        logger.LogInformation(
            "CreateUserAgreementAcceptances with types with userId = {userId}",
            userId);

        var agreementResult = await agreementsService.CreateUserAgreementAcceptances(userId, types);
        if (agreementResult.TryGetFault(out var error, out var agreement))
        {
            activity?.SetStatus(ActivityStatusCode.Error, error.ToString());
            logger.LogInformation(
                "CreateUserAgreementAcceptances with types with userId = {userId} finished with fault = {StatusCode}",
                userId,
                error);
            return error;
        }
        
        logger.LogInformation(
            "CreateUserAgreementAcceptances with types with userId = {userId} was successful",
            userId);

        return agreement;
    }

    public async Task<Result<UserAgreementAcceptance, IAgreementsService.AgreementError>> GetActiveUserAgreementAcceptance(Guid userId, AgreementType type)
    {
        using var activity = StudioActivitySource.Source.StartActivity($"{StudioActivitySource.Name}.{StudioActivitySource.Activity.AgreementServiceActivity.GetActiveUserAgreementAcceptance}");
        
        logger.LogInformation(
            "GetActiveUserAgreementAcceptance with types with userId = {userId}",
            userId);

        var agreementResult = await agreementsService.GetActiveUserAgreementAcceptance(userId, type);
        if (agreementResult.TryGetFault(out var error, out var agreement))
        {
            activity?.SetStatus(ActivityStatusCode.Error, error.ToString());
            logger.LogInformation(
                "GetActiveUserAgreementAcceptance with types with userId = {userId} finished with fault = {StatusCode}",
                userId,
                error);
            return error;
        }
        
        logger.LogInformation(
            "GetActiveUserAgreementAcceptance with types with userId = {userId} was successful",
            userId);

        return agreement;
    }

    public async Task<Result<UserAgreementAcceptance[], IAgreementsService.AgreementError>> GetActiveUserAgreementAcceptances(Guid userId)
    {
        using var activity = StudioActivitySource.Source.StartActivity($"{StudioActivitySource.Name}.{StudioActivitySource.Activity.AgreementServiceActivity.GetActiveUserAgreementAcceptances}");
        
        logger.LogInformation(
            "GetActiveUserAgreementAcceptances with types with userId = {userId}",
            userId);

        var agreementResult = await agreementsService.GetActiveUserAgreementAcceptances(userId);
        if (agreementResult.TryGetFault(out var error, out var agreement))
        {
            activity?.SetStatus(ActivityStatusCode.Error, error.ToString());
            logger.LogInformation(
                "GetActiveUserAgreementAcceptances with types with userId = {userId} finished with fault = {StatusCode}",
                userId,
                error);
            return error;
        }
        
        logger.LogInformation(
            "GetActiveUserAgreementAcceptances with types with userId = {userId} was successful",
            userId);

        return agreement;
    }
}