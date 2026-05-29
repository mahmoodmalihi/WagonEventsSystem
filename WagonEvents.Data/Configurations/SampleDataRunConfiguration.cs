using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WagonEvents.Core.Models;

namespace WagonEvents.Data.Configurations;

public class SampleDataRunConfiguration : IEntityTypeConfiguration<SampleDataRun>
{
    public void Configure(EntityTypeBuilder<SampleDataRun> builder)
    {
        builder.ToTable("SampleDataRuns");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityColumn();
        builder.Property(e => e.SeedKey).IsRequired().HasColumnType("nvarchar(100)");
        builder.Property(e => e.PersianYear).IsRequired();
        builder.Property(e => e.Description).HasColumnType("nvarchar(500)");
        builder.Property(e => e.CreatedAt).IsRequired().HasColumnType("datetime2");
        builder.Property(e => e.CreatedBy).HasColumnType("nvarchar(100)");
        builder.HasIndex(e => e.SeedKey).IsUnique();
    }
}
