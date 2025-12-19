using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAF.Domain.STB;

namespace SAF.Infrastructure.Configurations;

public class StbEstructuraOrganizativaConfiguration : IEntityTypeConfiguration<StbEstructuraOrganizativa>
{
    public void Configure(EntityTypeBuilder<StbEstructuraOrganizativa> builder)
    {
        builder.ToTable("StbEstructuraOrganizativa", "STB");

        builder.HasKey(x => x.StbEstructuraOrganizativaID);

        builder.HasOne(x => x.Padre)
            .WithMany()
            .HasForeignKey(x => x.ObjStbEstructuraOrgPadreID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
