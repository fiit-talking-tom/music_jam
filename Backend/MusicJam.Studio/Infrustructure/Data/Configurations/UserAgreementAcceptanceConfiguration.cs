using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MusicJam.Studio.Models.Agreements;

namespace MusicJam.Studio.Infrustructure.Data.Configurations;

internal sealed class UserAgreementAcceptanceConfiguration : IEntityTypeConfiguration<UserAgreementAcceptance>
{
    private const string AgreementIdPropertyName = "AgreementId";

    public void Configure(EntityTypeBuilder<UserAgreementAcceptance> builder)
    {
        builder.ToTable("user_agreement_acceptances");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId).IsRequired();
        builder.Property<Guid>(AgreementIdPropertyName).IsRequired();
        builder.Property(x => x.AcceptedAt).IsRequired();
        builder.Property(x => x.RevokedAt);

        builder
            .HasIndex(nameof(UserAgreementAcceptance.UserId), AgreementIdPropertyName)
            .IsUnique();

        builder.HasOne(x => x.Agreement)
            .WithMany()
            .HasForeignKey(AgreementIdPropertyName)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(x => x.Agreement).AutoInclude();
    }
}
