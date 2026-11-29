using MusicJam.Studio.Models.Agreements;
using MusicJam.Studio.Storages.AgreementsStorage;
using Shared;

namespace MusicJam.Studio.Services.AgreementsService;

internal class AgreementsService(IAgreementsStorage agreementsStorage) : IAgreementsService
{
    public async Task<Result<Agreement, IAgreementsService.AgreementError>> GetLatestByType(AgreementType type)
    {
        var agreement = await agreementsStorage.GetLatestByType(type);
        if (agreement is null)
        {
            return IAgreementsService.AgreementError.AgreementNotFound;
        }

        return agreement;
    }

    public async Task<Result<UserAgreementAcceptance, IAgreementsService.AgreementError>> CreateUserAgreementAcceptance(
        Guid userId, AgreementType type)
    {
        var agreementResult = await GetLatestByType(type);
        if (agreementResult.TryGetFault(out var agreementError, out var agreement))
        {
            return agreementError;
        }

        var acceptance = new UserAgreementAcceptance
        {
            UserId = userId,
            Agreement = agreement,
            AcceptedAt = DateTime.UtcNow
        };

        await agreementsStorage.SaveUserAgreementAcceptance(acceptance);

        return acceptance;
    }

    public async Task<Result<UserAgreementAcceptance[], IAgreementsService.AgreementError>>
        CreateUserAgreementAcceptances(
            Guid userId,
            AgreementType[] types)
    {
        var acceptances = new List<UserAgreementAcceptance>();
        var errorCount = 0;

        foreach (var type in types)
        {
            var acceptanceResult = await CreateUserAgreementAcceptance(userId, type);
            if (acceptanceResult.TryGetFault(out _, out var acceptance))
            {
                errorCount++;
                continue;
            }

            acceptances.Add(acceptance);
        }

        if (errorCount > 0)
        {
            return IAgreementsService.AgreementError.SomeAgreementsNotAccepted;
        }

        return acceptances.ToArray();
    }

    public async Task<Result<UserAgreementAcceptance, IAgreementsService.AgreementError>>
        GetActiveUserAgreementAcceptance(
            Guid userId, AgreementType type)
    {
        var acceptances = await agreementsStorage.GetUserAgreementAcceptances(userId);

        var acceptance = acceptances.FirstOrDefault(a =>
            a.Agreement.Type == type
            && a.Agreement.IsActive
            && a.RevokedAt == null);

        if (acceptance is null)
        {
            return IAgreementsService.AgreementError.ActiveUserAgreementAcceptanceNotFound;
        }

        return acceptance;
    }

    public async Task<Result<UserAgreementAcceptance[], IAgreementsService.AgreementError>>
        GetActiveUserAgreementAcceptances(Guid userId)
    {
        var acceptances = await agreementsStorage.GetUserAgreementAcceptances(userId);

        return acceptances
            .Where(a => a.Agreement.IsActive && a.RevokedAt == null)
            .ToArray();
    }
}
