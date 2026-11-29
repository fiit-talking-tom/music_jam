using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MusicJam.Studio.Models.Agreements;

namespace MusicJam.Studio.Infrustructure.Data.Configurations;

internal sealed class UserAgreementAcceptanceConfiguration : IEntityTypeConfiguration<UserAgreementAcceptance>
{
    public void Configure(EntityTypeBuilder<UserAgreementAcceptance> builder)
    {
        builder.ToTable("user_agreement_acceptances");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.AgreementId).IsRequired();
        builder.Property(x => x.AcceptedAt).IsRequired();
        builder.Property(x => x.RevokedAt);

        builder.HasIndex(x => new { x.UserId, x.AgreementId }).IsUnique();

        builder.HasOne(x => x.Agreement)
            .WithMany()
            .HasForeignKey(x => x.AgreementId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
