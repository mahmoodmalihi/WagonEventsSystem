using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WagonEvents.Core.Models;

namespace WagonEvents.Data.Configurations;

/// <summary>
/// پیکربندی جدول StatusDetails در دیتابیس
/// </summary>
public class StatusDetailConfiguration : IEntityTypeConfiguration<StatusDetail>
{
    public void Configure(EntityTypeBuilder<StatusDetail> builder)
    {
        builder.ToTable("StatusDetails");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .UseIdentityColumn();

        builder.Property(e => e.Status)
            .IsRequired()
            .HasColumnType("nvarchar(50)");

        builder.Property(e => e.Status2)
            .IsRequired()
            .HasColumnType("nvarchar(50)");

        builder.Property(e => e.MainDesc)
            .IsRequired()
            .HasColumnType("nvarchar(200)");

        builder.Property(e => e.DetailName)
            .IsRequired()
            .HasColumnType("nvarchar(200)");

        builder.HasIndex(e => new { e.Status, e.MainId, e.StatusDetailId, e.DetailName })
            .IsUnique()
            .HasDatabaseName("UX_StatusDetails_Status_MainId_Detail");
    }
}
