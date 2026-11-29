using MusicJam.Studio.Models.Agreements;
using Shared;

namespace MusicJam.Studio.Services.AgreementsService;

public interface IAgreementsService
{
    public enum AgreementError
    {
        AgreementNotFound,
    }

    public Task<Result<Agreement, AgreementError>> GetLatestByType(AgreementType type);

    public Task<Result<UserAgreementAcceptance, AgreementError>> CreateUserAgreementAcceptance(
        Guid userId,
        AgreementType type);

    public Task<Result<UserAgreementAcceptance[], AgreementError>> CreateUserAgreementAcceptances(
        Guid userId,
        AgreementType[] types);

    public Task<Result<UserAgreementAcceptance, AgreementError>> GetUserAgreementAcceptance(
        Guid userId,
        AgreementType type);

    public Task<Result<UserAgreementAcceptance[], AgreementError>> GetUserAgreementAcceptances(Guid userId);
}
