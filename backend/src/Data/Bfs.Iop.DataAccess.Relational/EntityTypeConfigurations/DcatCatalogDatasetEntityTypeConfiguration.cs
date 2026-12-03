using Bfs.Iop.DataAccess.Relational.Entities;
using Bfs.Iop.DataAccess.Relational.EntityTypeConfigurations.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bfs.Iop.DataAccess.Relational.EntityTypeConfigurations;

internal class DcatCatalogDatasetEntityTypeConfiguration : EntityTypeConfiguration<DcatCatalogDataset>
{
    public override void Configure(EntityTypeBuilder<DcatCatalogDataset> builder)
    {
        builder.ToTable(nameof(DcatCatalogDataset).ToSnakeCase());

        builder.HasIndex(i => new { i.DcatCatalogId, i.DatasetId }).IsUnique();

        builder
            .HasOne(c => c.DcatCatalog)
            .WithMany(c => c.Datasets)
            .HasForeignKey(c => c.DcatCatalogId)
            .IsRequired(true)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(c => c.Dataset)
            .WithMany()
            .HasForeignKey(c => c.DatasetId)
            .IsRequired(true)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
