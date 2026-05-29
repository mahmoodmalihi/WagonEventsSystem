using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WagonEvents.Core.Models;

namespace WagonEvents.Data.Configurations;

public class WagonTypeConfiguration : IEntityTypeConfiguration<WagonType>
{
    public void Configure(EntityTypeBuilder<WagonType> builder)
    {
        ConfigureTitleEntity(builder, "WagonTypes", 100);
        builder.HasIndex(e => e.Title).IsUnique();
    }

    internal static void ConfigureTitleEntity<T>(EntityTypeBuilder<T> builder, string table, int titleLength)
        where T : MasterDataEntity
    {
        builder.ToTable(table);
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityColumn();
        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.CreatedAt).IsRequired().HasColumnType("datetime2");
        builder.Property(e => e.UpdatedAt).HasColumnType("datetime2");
        builder.Property("Title").IsRequired().HasColumnType($"nvarchar({titleLength})");
    }
}

public class WagonConfiguration : IEntityTypeConfiguration<Wagon>
{
    public void Configure(EntityTypeBuilder<Wagon> builder)
    {
        builder.ToTable("Wagons");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityColumn();
        builder.Ignore(e => e.Title);
        builder.Property(e => e.WagonNumber).IsRequired().HasColumnType("nvarchar(50)");
        builder.Property(e => e.OwnershipType).IsRequired().HasColumnType("nvarchar(50)").HasDefaultValue("ملکی");
        builder.Property(e => e.OwnerCompanySnapshot).IsRequired().HasColumnType("nvarchar(200)").HasDefaultValue("نورالرضا");
        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.CreatedAt).IsRequired().HasColumnType("datetime2");
        builder.Property(e => e.UpdatedAt).HasColumnType("datetime2");
        builder.HasIndex(e => e.WagonNumber).IsUnique();
        builder.HasOne(e => e.WagonType).WithMany().HasForeignKey(e => e.WagonTypeId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class StatusLevel1Configuration : IEntityTypeConfiguration<StatusLevel1>
{
    public void Configure(EntityTypeBuilder<StatusLevel1> builder)
    {
        builder.ToTable("StatusLevel1");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityColumn();
        builder.Property(e => e.Status).IsRequired().HasColumnType("nvarchar(50)");
        builder.Property(e => e.Title).IsRequired().HasColumnType("nvarchar(100)");
        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.CreatedAt).IsRequired().HasColumnType("datetime2");
        builder.Property(e => e.UpdatedAt).HasColumnType("datetime2");
        builder.HasIndex(e => new { e.Status, e.Title }).IsUnique();
    }
}

public class StatusLevel2Configuration : IEntityTypeConfiguration<StatusLevel2>
{
    public void Configure(EntityTypeBuilder<StatusLevel2> builder)
    {
        WagonTypeConfiguration.ConfigureTitleEntity(builder, "StatusLevel2", 100);
        builder.HasIndex(e => new { e.StatusLevel1Id, e.Title }).IsUnique();
        builder.HasOne(e => e.StatusLevel1).WithMany().HasForeignKey(e => e.StatusLevel1Id).OnDelete(DeleteBehavior.Restrict);
    }
}

public class StatusLevel3Configuration : IEntityTypeConfiguration<StatusLevel3>
{
    public void Configure(EntityTypeBuilder<StatusLevel3> builder)
    {
        WagonTypeConfiguration.ConfigureTitleEntity(builder, "StatusLevel3", 100);
        builder.HasIndex(e => new { e.StatusLevel2Id, e.Title }).IsUnique();
        builder.HasOne(e => e.StatusLevel2).WithMany().HasForeignKey(e => e.StatusLevel2Id).OnDelete(DeleteBehavior.Restrict);
    }
}

public class StationConfiguration : IEntityTypeConfiguration<Station>
{
    public void Configure(EntityTypeBuilder<Station> builder)
    {
        WagonTypeConfiguration.ConfigureTitleEntity(builder, "Stations", 100);
        builder.Property(e => e.Code).HasColumnType("nvarchar(50)");
        builder.HasIndex(e => e.Title).IsUnique();
    }
}

public class RouteConfiguration : IEntityTypeConfiguration<Route>
{
    public void Configure(EntityTypeBuilder<Route> builder)
    {
        builder.ToTable("Routes", t =>
        {
            t.HasCheckConstraint("CK_Routes_DistanceKm", "[DistanceKm] > 0");
            t.HasCheckConstraint("CK_Routes_Stations_Different", "[FromStationId] <> [ToStationId]");
        });
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityColumn();
        builder.Ignore(e => e.Title);
        builder.Property(e => e.RouteCode).IsRequired();
        builder.Property(e => e.DistanceKm).IsRequired();
        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.CreatedAt).IsRequired().HasColumnType("datetime2");
        builder.Property(e => e.UpdatedAt).HasColumnType("datetime2");
        builder.HasIndex(e => e.RouteCode).IsUnique();
        builder.HasOne(e => e.FromStation).WithMany().HasForeignKey(e => e.FromStationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.ToStation).WithMany().HasForeignKey(e => e.ToStationId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ContractorConfiguration : IEntityTypeConfiguration<Contractor>
{
    public void Configure(EntityTypeBuilder<Contractor> builder)
    {
        WagonTypeConfiguration.ConfigureTitleEntity(builder, "Contractors", 200);
        builder.HasIndex(e => e.Title).IsUnique();
    }
}

public class CompanyRoleConfiguration : IEntityTypeConfiguration<CompanyRole>
{
    public void Configure(EntityTypeBuilder<CompanyRole> builder)
    {
        WagonTypeConfiguration.ConfigureTitleEntity(builder, "CompanyRoles", 100);
        builder.HasIndex(e => e.Title).IsUnique();
    }
}

public class ExactLocationConfiguration : IEntityTypeConfiguration<ExactLocation>
{
    public void Configure(EntityTypeBuilder<ExactLocation> builder)
    {
        WagonTypeConfiguration.ConfigureTitleEntity(builder, "ExactLocations", 150);
        builder.HasIndex(e => e.Title).IsUnique();
    }
}
