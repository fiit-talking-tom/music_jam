using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MusicJam.Studio.Infrustructure.Entities;

namespace MusicJam.Studio.Infrustructure.Data.Configurations;

public class RequestedItemConfiguration
{
    public void Configure(EntityTypeBuilder<RequestedItemDto> builder)
    {
        builder.ToTable("requested_items");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Value).IsRequired();
        builder.Property(x => x.UserId).IsRequired();
    }
}
