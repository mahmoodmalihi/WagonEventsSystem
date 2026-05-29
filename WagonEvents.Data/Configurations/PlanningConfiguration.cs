using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WagonEvents.Core.Models;

namespace WagonEvents.Data.Configurations;

public class PlanningConfiguration :
    IEntityTypeConfiguration<RailwayMovementRequest>,
    IEntityTypeConfiguration<MovementProgram>,
    IEntityTypeConfiguration<MovementProgramDate>,
    IEntityTypeConfiguration<MovementProgramLeg>,
    IEntityTypeConfiguration<MovementProgramWagon>,
    IEntityTypeConfiguration<MovementPlan>,
    IEntityTypeConfiguration<MovementPlanException>,
    IEntityTypeConfiguration<FleetAllocation>,
    IEntityTypeConfiguration<RentalType>,
    IEntityTypeConfiguration<WagonRentalPlan>,
    IEntityTypeConfiguration<WagonMaintenancePlan>,
    IEntityTypeConfiguration<WagonDetachment>
{
    public void Configure(EntityTypeBuilder<RailwayMovementRequest> b)
    {
        b.ToTable("RailwayMovementRequests");
        Key(b);
        Date(b.Property(x => x.RequestDate));
        Text(b.Property(x => x.TrainNumber), 50, true);
        Text(b.Property(x => x.FromStationSnapshot), 100, true);
        Text(b.Property(x => x.ToStationSnapshot), 100, true);
        b.Property(x => x.DepartureTime).HasColumnType("time");
        b.Property(x => x.ArrivalTime).HasColumnType("time");
        Text(b.Property(x => x.RequiredWagonTypeSnapshot), 100);
        Text(b.Property(x => x.RequestType), 50, true);
        Text(b.Property(x => x.RequestStatus), 50, true);
        Audit(b);
        b.HasIndex(x => new { x.RequestDate, x.TrainNumber, x.RouteId });
        b.HasIndex(x => x.RequestDate);
        b.HasIndex(x => x.TrainNumber);
        b.HasIndex(x => x.RouteCode);
        b.HasIndex(x => x.RequestStatus);
    }

    public void Configure(EntityTypeBuilder<MovementProgram> b)
    {
        b.ToTable("MovementPrograms");
        Key(b);
        Text(b.Property(x => x.Title), 200, true);
        Text(b.Property(x => x.ProgramType), 50, true);
        Date(b.Property(x => x.StartDate));
        Date(b.Property(x => x.EndDate));
        Date(b.Property(x => x.SingleDate));
        Text(b.Property(x => x.SelectedWeekDays), 100);
        Text(b.Property(x => x.OperatorContractorSnapshot), 200);
        Text(b.Property(x => x.ProgramStatus), 50, true);
        Audit(b);
        b.HasIndex(x => x.ProgramType);
        b.HasIndex(x => x.StartDate);
        b.HasIndex(x => x.EndDate);
        b.HasIndex(x => x.ProgramStatus);
    }

    public void Configure(EntityTypeBuilder<MovementProgramDate> b)
    {
        b.ToTable("MovementProgramDates");
        Key(b);
        Date(b.Property(x => x.DateValue));
        Text(b.Property(x => x.DateType), 50, true);
        b.Property(x => x.CreatedAt).IsRequired().HasColumnType("datetime2");
        b.HasOne(x => x.MovementProgram).WithMany(x => x.Dates).HasForeignKey(x => x.MovementProgramId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => new { x.MovementProgramId, x.DateValue, x.DateType }).IsUnique();
    }

    public void Configure(EntityTypeBuilder<MovementProgramLeg> b)
    {
        b.ToTable("MovementProgramLegs");
        Key(b);
        Text(b.Property(x => x.TrainNumber), 50, true);
        Text(b.Property(x => x.FromStationSnapshot), 100, true);
        Text(b.Property(x => x.ToStationSnapshot), 100, true);
        b.Property(x => x.DepartureTime).HasColumnType("time");
        b.Property(x => x.ArrivalTime).HasColumnType("time");
        Text(b.Property(x => x.MovementStatusType), 50, true);
        b.HasOne(x => x.MovementProgram).WithMany(x => x.Legs).HasForeignKey(x => x.MovementProgramId).OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<MovementProgramWagon> b)
    {
        b.ToTable("MovementProgramWagons");
        Key(b);
        Text(b.Property(x => x.WagonNumberSnapshot), 50, true);
        Text(b.Property(x => x.WagonTypeSnapshot), 100);
        Date(b.Property(x => x.ActiveFromDate));
        Date(b.Property(x => x.ActiveToDate));
        b.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        b.HasOne(x => x.MovementProgram).WithMany(x => x.Wagons).HasForeignKey(x => x.MovementProgramId).OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<MovementPlan> b)
    {
        b.ToTable("MovementPlans");
        Key(b);
        Date(b.Property(x => x.PlanDate));
        Date(b.Property(x => x.BaseDate));
        Text(b.Property(x => x.WagonNumberSnapshot), 50, true);
        Text(b.Property(x => x.WagonTypeSnapshot), 100);
        Text(b.Property(x => x.TrainNumber), 50, true);
        Text(b.Property(x => x.FromStationSnapshot), 100, true);
        Text(b.Property(x => x.ToStationSnapshot), 100, true);
        Date(b.Property(x => x.DepartureDate));
        Date(b.Property(x => x.ArrivalDate));
        b.Property(x => x.DepartureTime).HasColumnType("time");
        b.Property(x => x.ArrivalTime).HasColumnType("time");
        Text(b.Property(x => x.ContractorSnapshot), 200);
        Text(b.Property(x => x.MovementStatusType), 50, true);
        Text(b.Property(x => x.AllocationType), 50, true);
        Text(b.Property(x => x.PlanStatus), 50, true);
        Audit(b);
        b.HasIndex(x => new { x.PlanDate, x.WagonId, x.TrainNumber, x.RouteId });
        b.HasIndex(x => x.PlanDate);
        b.HasIndex(x => x.DepartureDate);
        b.HasIndex(x => x.WagonId);
        b.HasIndex(x => x.TrainNumber);
        b.HasIndex(x => x.RouteCode);
        b.HasIndex(x => x.PlanStatus);
        b.HasIndex(x => x.IsConfirmed);
        b.HasIndex(x => x.IsConvertedToEvent);
    }

    public void Configure(EntityTypeBuilder<MovementPlanException> b)
    {
        b.ToTable("MovementPlanExceptions");
        Key(b);
        Text(b.Property(x => x.ExceptionType), 100, true);
        Text(b.Property(x => x.OldValue), 500);
        Text(b.Property(x => x.NewValue), 500);
        Audit(b);
    }

    public void Configure(EntityTypeBuilder<FleetAllocation> b)
    {
        b.ToTable("FleetAllocations");
        Key(b);
        Text(b.Property(x => x.WagonNumberSnapshot), 50, true);
        Text(b.Property(x => x.WagonTypeSnapshot), 100);
        Text(b.Property(x => x.AllocationType), 50, true);
        Text(b.Property(x => x.AllocationStatus), 50, true);
        Audit(b);
        b.HasIndex(x => x.WagonId);
        b.HasIndex(x => x.AllocationStatus);
        b.HasIndex(x => x.AllocationType);
        b.HasIndex(x => x.RailwayMovementRequestId);
        b.HasIndex(x => x.MovementProgramId);
    }

    public void Configure(EntityTypeBuilder<RentalType> b)
    {
        b.ToTable("RentalTypes");
        Key(b);
        Text(b.Property(x => x.Title), 100, true);
        Text(b.Property(x => x.Direction), 50, true);
        b.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        b.Property(x => x.CreatedAt).IsRequired().HasColumnType("datetime2");
        b.Property(x => x.UpdatedAt).HasColumnType("datetime2");
        b.HasIndex(x => new { x.Title, x.Direction }).IsUnique();
    }

    public void Configure(EntityTypeBuilder<WagonRentalPlan> b)
    {
        b.ToTable("WagonRentalPlans");
        Key(b);
        Text(b.Property(x => x.RentalDirection), 50, true);
        Text(b.Property(x => x.RentalTypeSnapshot), 100, true);
        Text(b.Property(x => x.WagonNumberSnapshot), 50, true);
        Text(b.Property(x => x.WagonTypeSnapshot), 100);
        Text(b.Property(x => x.OwnerCompanySnapshot), 200);
        Text(b.Property(x => x.RenterCompanySnapshot), 200);
        Date(b.Property(x => x.StartDate));
        Date(b.Property(x => x.EndDate));
        Text(b.Property(x => x.FromStationSnapshot), 100);
        Text(b.Property(x => x.ToStationSnapshot), 100);
        Text(b.Property(x => x.TrainNumber), 50);
        Text(b.Property(x => x.RentalStatus), 50, true);
        Audit(b);
        b.HasIndex(x => x.WagonId);
        b.HasIndex(x => x.RentalDirection);
        b.HasIndex(x => x.StartDate);
        b.HasIndex(x => x.EndDate);
        b.HasIndex(x => x.RentalStatus);
    }

    public void Configure(EntityTypeBuilder<WagonMaintenancePlan> b)
    {
        b.ToTable("WagonMaintenancePlans");
        Key(b);
        Text(b.Property(x => x.WagonNumberSnapshot), 50, true);
        Text(b.Property(x => x.WagonTypeSnapshot), 100);
        Text(b.Property(x => x.MaintenanceType), 50, true);
        Text(b.Property(x => x.StatusSub1), 100, true);
        Text(b.Property(x => x.StatusSub2), 100, true);
        Text(b.Property(x => x.StatusSub3), 100, true);
        Date(b.Property(x => x.StartDate));
        Date(b.Property(x => x.EndDate));
        Text(b.Property(x => x.Location1), 100);
        Text(b.Property(x => x.Location2), 100);
        Text(b.Property(x => x.Location3), 100);
        Text(b.Property(x => x.ContractorSnapshot), 200);
        Text(b.Property(x => x.MaintenanceStatus), 50, true);
        Audit(b);
        b.HasIndex(x => x.WagonId);
        b.HasIndex(x => x.StartDate);
        b.HasIndex(x => x.EndDate);
        b.HasIndex(x => x.MaintenanceStatus);
    }

    public void Configure(EntityTypeBuilder<WagonDetachment> b)
    {
        b.ToTable("WagonDetachments");
        Key(b);
        Text(b.Property(x => x.WagonNumberSnapshot), 50, true);
        Date(b.Property(x => x.DetachDate));
        Text(b.Property(x => x.DetachStationSnapshot), 100);
        Text(b.Property(x => x.DetachLocation), 200);
        Text(b.Property(x => x.DetachReason), 200, true);
        Text(b.Property(x => x.ReplacementWagonNumberSnapshot), 50);
        Audit(b);
        b.HasIndex(x => x.WagonId);
        b.HasIndex(x => x.DetachDate);
        b.HasIndex(x => x.ReplacementWagonId);
    }

    private static void Key<T>(EntityTypeBuilder<T> b) where T : class
    {
        b.HasKey("Id");
        b.Property<int>("Id").UseIdentityColumn();
    }

    private static void Text(PropertyBuilder b, int len, bool required = false)
    {
        b.HasColumnType($"nvarchar({len})");
        if (required)
            b.IsRequired();
    }

    private static void Date(PropertyBuilder<DateTime> b) => b.HasColumnType("date");
    private static void Date(PropertyBuilder<DateTime?> b) => b.HasColumnType("date");

    private static void Audit<T>(EntityTypeBuilder<T> b) where T : class
    {
        b.Property<DateTime>("CreatedAt").IsRequired().HasColumnType("datetime2");
        b.Property<string?>("CreatedBy").HasColumnType("nvarchar(100)");
        b.Property<string?>("Description").HasColumnType("nvarchar(max)");
    }
}
