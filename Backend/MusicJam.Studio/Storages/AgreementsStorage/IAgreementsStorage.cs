using MusicJam.Studio.Models.Agreements;

namespace MusicJam.Studio.Storages.AgreementsStorage;

public interface IAgreementsStorage
{
    public Task<Agreement[]> GetVersionsByType(AgreementType type);

    public Task<UserAgreementAcceptance> SaveUserAgreementAcceptance(UserAgreementAcceptance acceptance);

    public Task<UserAgreementAcceptance[]> GetUserAgreementAcceptances(Guid userId);
}
