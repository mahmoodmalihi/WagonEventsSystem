using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Models;

namespace WagonEvents.Data.DbContexts;

/// <summary>
/// کانتکست اصلی دیتابیس برنامه
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<WagonEvent> WagonEvents => Set<WagonEvent>();
    public DbSet<StatusDetail> StatusDetails => Set<StatusDetail>();
    public DbSet<WagonType> WagonTypes => Set<WagonType>();
    public DbSet<Wagon> Wagons => Set<Wagon>();
    public DbSet<StatusLevel1> StatusLevel1 => Set<StatusLevel1>();
    public DbSet<StatusLevel2> StatusLevel2 => Set<StatusLevel2>();
    public DbSet<StatusLevel3> StatusLevel3 => Set<StatusLevel3>();
    public DbSet<Station> Stations => Set<Station>();
    public DbSet<Route> Routes => Set<Route>();
    public DbSet<Contractor> Contractors => Set<Contractor>();
    public DbSet<CompanyRole> CompanyRoles => Set<CompanyRole>();
    public DbSet<ExactLocation> ExactLocations => Set<ExactLocation>();
    public DbSet<SampleDataRun> SampleDataRuns => Set<SampleDataRun>();
    public DbSet<RailwayMovementRequest> RailwayMovementRequests => Set<RailwayMovementRequest>();
    public DbSet<MovementProgram> MovementPrograms => Set<MovementProgram>();
    public DbSet<MovementProgramDate> MovementProgramDates => Set<MovementProgramDate>();
    public DbSet<MovementProgramLeg> MovementProgramLegs => Set<MovementProgramLeg>();
    public DbSet<MovementProgramWagon> MovementProgramWagons => Set<MovementProgramWagon>();
    public DbSet<MovementPlan> MovementPlans => Set<MovementPlan>();
    public DbSet<MovementPlanException> MovementPlanExceptions => Set<MovementPlanException>();
    public DbSet<FleetAllocation> FleetAllocations => Set<FleetAllocation>();
    public DbSet<RentalType> RentalTypes => Set<RentalType>();
    public DbSet<WagonRentalPlan> WagonRentalPlans => Set<WagonRentalPlan>();
    public DbSet<WagonMaintenancePlan> WagonMaintenancePlans => Set<WagonMaintenancePlan>();
    public DbSet<WagonDetachment> WagonDetachments => Set<WagonDetachment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
