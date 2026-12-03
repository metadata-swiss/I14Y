using Bfs.Iop.DataAccess.Relational.Entities;
using Bfs.Iop.DataAccess.Relational.EntityTypeConfigurations.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bfs.Iop.DataAccess.Relational.EntityTypeConfigurations;

internal class DcatCatalogDataServiceEntityTypeConfiguration : EntityTypeConfiguration<DcatCatalogDataService>
{
    public override void Configure(EntityTypeBuilder<DcatCatalogDataService> builder)
    {
        builder.ToTable(nameof(DcatCatalogDataService).ToSnakeCase());

        builder.HasIndex(i => new { i.DcatCatalogId, i.DataServiceId }).IsUnique();

        builder
            .HasOne(c => c.DcatCatalog)
            .WithMany(c => c.DataServices)
            .HasForeignKey(c => c.DcatCatalogId)
            .IsRequired(true)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(c => c.DataService)
            .WithMany()
            .HasForeignKey(c => c.DataServiceId)
            .IsRequired(true)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
