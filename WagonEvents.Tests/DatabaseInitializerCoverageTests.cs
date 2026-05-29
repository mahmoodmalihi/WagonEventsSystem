using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;
using WagonEvents.Data.Seed;

namespace WagonEvents.Tests;

public class DatabaseInitializerCoverageTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public void DbContext_ModelIncludesAllPlanningTables()
    {
        using var context = CreateContext();
        var entityTypes = context.Model.GetEntityTypes().Select(x => x.GetTableName()).ToHashSet();

        foreach (var table in new[]
        {
            "RailwayMovementRequests",
            "MovementPrograms",
            "MovementProgramDates",
            "MovementProgramLegs",
            "MovementProgramWagons",
            "MovementPlans",
            "MovementPlanExceptions",
            "FleetAllocations",
            "RentalTypes",
            "WagonRentalPlans",
            "WagonMaintenancePlans",
            "WagonDetachments"
        })
        {
            Assert.Contains(table, entityTypes);
        }
    }

    [Fact]
    public void SchemaUpdater_ContainsCreateAndSafeUpdateScriptsForNewTables()
    {
        var script = string.Join(Environment.NewLine, DatabaseSchemaUpdater.GetSqlServerCommands());

        Assert.Contains("CREATE TABLE dbo.RailwayMovementRequests", script);
        Assert.Contains("CREATE TABLE dbo.MovementPlans", script);
        Assert.Contains("CREATE TABLE dbo.WagonRentalPlans", script);
        Assert.Contains("COL_LENGTH('dbo.MovementPlans', 'IsConfirmed') IS NULL", script);
        Assert.Contains("COL_LENGTH('dbo.WagonDetachments', 'ReplacementWagonId') IS NULL", script);
    }

    [Fact]
    public void SchemaUpdater_ContainsRequiredIndexesWithoutDropStatements()
    {
        var script = string.Join(Environment.NewLine, DatabaseSchemaUpdater.GetSqlServerCommands());

        foreach (var indexName in new[]
        {
            "IX_RailwayMovementRequests_RequestDate",
            "IX_MovementPrograms_ProgramType",
            "IX_MovementPlans_PlanDate",
            "IX_FleetAllocations_WagonId",
            "IX_WagonRentalPlans_StartDate",
            "IX_WagonMaintenancePlans_WagonId",
            "IX_WagonDetachments_DetachDate"
        })
        {
            Assert.Contains(indexName, script);
        }

        Assert.DoesNotContain("DROP TABLE", script, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("TRUNCATE TABLE", script, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SeedData_DoesNotDuplicateRentalTypesOrContractors()
    {
        await using var context = CreateContext();

        await DatabaseSeeder.SeedAsync(context);
        var firstRentalCount = await context.RentalTypes.CountAsync();
        var firstContractorCount = await context.Contractors.CountAsync();

        await DatabaseSeeder.SeedAsync(context);
        var secondRentalCount = await context.RentalTypes.CountAsync();
        var secondContractorCount = await context.Contractors.CountAsync();

        Assert.True(firstRentalCount >= 8);
        Assert.Equal(firstRentalCount, secondRentalCount);
        Assert.Equal(firstContractorCount, secondContractorCount);
        Assert.True(await context.Contractors.AnyAsync(x => x.Title == "نورالرضا"));
    }

    [Fact]
    public async Task InitializerPattern_DoesNotDeleteExistingDataWhenSeederRunsAgain()
    {
        await using var context = CreateContext();
        context.Wagons.Add(new Wagon
        {
            WagonNumber = "EXISTING",
            CreatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        await DatabaseSeeder.SeedAsync(context);
        await DatabaseSeeder.SeedAsync(context);

        Assert.True(await context.Wagons.AnyAsync(x => x.WagonNumber == "EXISTING"));
    }
}
