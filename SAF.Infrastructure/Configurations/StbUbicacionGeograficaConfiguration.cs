using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAF.Domain.STB;

namespace SAF.Infrastructure.Configurations;

public class StbUbicacionGeograficaConfiguration : IEntityTypeConfiguration<StbUbicacionGeografica>
{
    public void Configure(EntityTypeBuilder<StbUbicacionGeografica> builder)
    {
        builder.ToTable("StbUbicacionGeografica", "STB");

        builder.HasKey(x => x.StbUbicacionGeograficaID);

        builder.HasOne(x => x.Padre)
            .WithMany()
            .HasForeignKey(x => x.ObjStbUbicGeoPadreID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
