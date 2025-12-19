using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAF.Domain.STB;

namespace SAF.Infrastructure.Configurations;

public class StbParametroConfiguration : IEntityTypeConfiguration<StbParametro>
{
    public void Configure(EntityTypeBuilder<StbParametro> builder)
    {
        builder.ToTable("StbParametro", "STB");

        builder.HasKey(p => p.StbParametroID);

        builder.HasOne(p => p.Padre)
            .WithMany()
            .HasForeignKey(p => p.ObjStbParametroPadreID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
