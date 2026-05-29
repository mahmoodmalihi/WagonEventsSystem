using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WagonEvents.Core.Models;

namespace WagonEvents.Data.Configurations;

/// <summary>
/// پیکربندی جدول WagonEvents در دیتابیس
/// </summary>
public class WagonEventConfiguration : IEntityTypeConfiguration<WagonEvent>
{
    public void Configure(EntityTypeBuilder<WagonEvent> builder)
    {
        builder.ToTable("WagonEvents", t =>
        {
            // Check: Status only Active or Stop
            t.HasCheckConstraint("CK_WagonEvents_Status", "[Status] IN (N'Active', N'Stop')");

            // Check: CompanyContractorRole only بهره بردار or تعمیرات
            t.HasCheckConstraint("CK_WagonEvents_CompanyContractorRole",
                "[CompanyContractorRole] IN (N'بهره بردار', N'تعمیرات')");

            // Check: DistanceKm >= 0
            t.HasCheckConstraint("CK_WagonEvents_DistanceKm", "[DistanceKm] >= 0");

            // Check: Stop events must not have route data
            t.HasCheckConstraint("CK_WagonEvents_Stop_NoRoute",
                "[Status] <> N'Stop' OR ([RouteCode] IS NULL AND [FromStation] IS NULL AND [ToStation] IS NULL AND [DistanceKm] = 0)");

            // Check: Active events must have route data
            t.HasCheckConstraint("CK_WagonEvents_Active_HasRoute",
                "[Status] <> N'Active' OR ([RouteCode] IS NOT NULL AND [FromStation] IS NOT NULL AND [ToStation] IS NOT NULL AND [DistanceKm] > 0)");
        });

        builder.HasKey(e => e.EventId);

        builder.Property(e => e.EventId)
            .UseIdentityColumn();

        builder.Property(e => e.EventDate)
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(e => e.WagonNumber)
            .IsRequired()
            .HasColumnType("nvarchar(50)");

        builder.Property(e => e.WagonType)
            .HasColumnType("nvarchar(50)");

        builder.Property(e => e.Status)
            .IsRequired()
            .HasColumnType("nvarchar(50)");

        builder.Property(e => e.StatusSub1)
            .IsRequired()
            .HasColumnType("nvarchar(50)");

        builder.Property(e => e.StatusSub2)
            .IsRequired()
            .HasColumnType("nvarchar(50)");

        builder.Property(e => e.StatusSub3)
            .IsRequired()
            .HasColumnType("nvarchar(50)");

        builder.Property(e => e.Location1)
            .HasColumnType("nvarchar(200)");

        builder.Property(e => e.Location2)
            .HasColumnType("nvarchar(200)");

        builder.Property(e => e.Location3)
            .HasColumnType("nvarchar(200)");

        builder.Property(e => e.RouteCode);

        builder.Property(e => e.FromStation)
            .HasColumnType("nvarchar(100)");

        builder.Property(e => e.ToStation)
            .HasColumnType("nvarchar(100)");

        builder.Property(e => e.CompanyContractor)
            .HasColumnType("nvarchar(100)");

        builder.Property(e => e.CompanyContractorRole)
            .HasColumnType("nvarchar(50)");

        builder.Property(e => e.CreatedBy)
            .HasColumnType("nvarchar(100)");

        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("datetime2");

        builder.Property(e => e.Description)
            .HasColumnType("nvarchar(max)");

        builder.Property(e => e.RowVersion)
            .IsRowVersion();

        builder.HasOne<Wagon>().WithMany().HasForeignKey(e => e.WagonId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<WagonType>().WithMany().HasForeignKey(e => e.WagonTypeId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<StatusLevel1>().WithMany().HasForeignKey(e => e.StatusLevel1Id).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<StatusLevel2>().WithMany().HasForeignKey(e => e.StatusLevel2Id).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<StatusLevel3>().WithMany().HasForeignKey(e => e.StatusLevel3Id).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Route>().WithMany().HasForeignKey(e => e.RouteId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Station>().WithMany().HasForeignKey(e => e.FromStationId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Station>().WithMany().HasForeignKey(e => e.ToStationId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Contractor>().WithMany().HasForeignKey(e => e.ContractorId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<CompanyRole>().WithMany().HasForeignKey(e => e.CompanyRoleId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<ExactLocation>().WithMany().HasForeignKey(e => e.ExactLocationId).OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(e => e.EventDate)
            .HasDatabaseName("IX_WagonEvents_EventDate");

        builder.HasIndex(e => e.WagonNumber)
            .HasDatabaseName("IX_WagonEvents_WagonNumber");

        builder.HasIndex(e => new { e.Status, e.StatusSub1, e.StatusSub2, e.StatusSub3 })
            .HasDatabaseName("IX_WagonEvents_Status_SubStatus");

        builder.HasIndex(e => new { e.CompanyContractor, e.CompanyContractorRole })
            .HasDatabaseName("IX_WagonEvents_CompanyContractor_Role");

        builder.HasIndex(e => new { e.RouteCode, e.FromStation, e.ToStation })
            .HasDatabaseName("IX_WagonEvents_Route_Stations");
    }
}
