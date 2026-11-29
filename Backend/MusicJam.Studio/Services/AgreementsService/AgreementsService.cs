using MusicJam.Studio.Models.Agreements;
using Shared;

namespace MusicJam.Studio.Services.AgreementsService;

internal class AgreementsService : IAgreementsService
{
    public Task<Result<Agreement, IAgreementsService.AgreementError>> GetLatestByType(AgreementType type)
    {
        throw new NotImplementedException();
    }

    public Task<Result<UserAgreementAcceptance, IAgreementsService.AgreementError>> CreateUserAgreementAcceptance(Guid userId, AgreementType type)
    {
        throw new NotImplementedException();
    }

    public Task<Result<UserAgreementAcceptance[], IAgreementsService.AgreementError>> CreateUserAgreementAcceptances(Guid userId, AgreementType[] types)
    {
        throw new NotImplementedException();
    }

    public Task<Result<UserAgreementAcceptance, IAgreementsService.AgreementError>> GetUserAgreementAcceptance(Guid userId, AgreementType type)
    {
        throw new NotImplementedException();
    }

    public Task<Result<UserAgreementAcceptance[], IAgreementsService.AgreementError>> GetUserAgreementAcceptances(Guid userId)
    {
        throw new NotImplementedException();
    }
}
