using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAF.Domain.STB;

namespace SAF.Infrastructure.Configurations;

public class StbCatalogoConfiguration : IEntityTypeConfiguration<StbCatalogo>
{
    public void Configure(EntityTypeBuilder<StbCatalogo> builder)
    {
        builder.ToTable("StbCatalogo", "STB");

        builder.HasKey(c => c.StbCatalogoID);

        builder.HasOne(c => c.Padre)
            .WithMany()
            .HasForeignKey(c => c.ObjStbCatalogoPadreID)
            .OnDelete(DeleteBehavior.Restrict);


    }
}
