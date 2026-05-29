using Microsoft.EntityFrameworkCore;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Seed;

public static class DatabaseSchemaUpdater
{
    public static async Task EnsureSchemaAsync(AppDbContext context)
    {
        if (!context.Database.IsRelational() ||
            context.Database.ProviderName?.Contains("SqlServer", StringComparison.OrdinalIgnoreCase) != true)
            return;

        foreach (var command in GetCommands())
            await context.Database.ExecuteSqlRawAsync(command);
    }

    private static IEnumerable<string> GetCommands()
    {
        yield return """
IF OBJECT_ID(N'dbo.StatusDetails', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StatusDetails (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_StatusDetails PRIMARY KEY,
        Status nvarchar(50) NOT NULL,
        Status2 nvarchar(50) NOT NULL,
        MainId int NOT NULL,
        MainDesc nvarchar(200) NOT NULL,
        StatusDetailId int NOT NULL,
        DetailName nvarchar(200) NOT NULL
    );
    CREATE UNIQUE INDEX UX_StatusDetails_Status_MainId_Detail ON dbo.StatusDetails(Status, MainId, StatusDetailId, DetailName);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.WagonEvents', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WagonEvents (
        EventId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_WagonEvents PRIMARY KEY,
        EventDate date NOT NULL,
        WagonNumber nvarchar(50) NOT NULL,
        WagonType nvarchar(50) NULL,
        Status nvarchar(50) NOT NULL,
        StatusSub1 nvarchar(50) NOT NULL,
        StatusSub2 nvarchar(50) NOT NULL,
        StatusSub3 nvarchar(50) NOT NULL,
        Location1 nvarchar(200) NULL,
        Location2 nvarchar(200) NULL,
        Location3 nvarchar(200) NULL,
        RouteCode int NULL,
        FromStation nvarchar(100) NULL,
        ToStation nvarchar(100) NULL,
        DistanceKm int NOT NULL CONSTRAINT DF_WagonEvents_DistanceKm DEFAULT(0),
        CompanyContractor nvarchar(100) NULL,
        CompanyContractorRole nvarchar(50) NOT NULL,
        CreatedBy nvarchar(100) NULL,
        CreatedAt datetime2 NOT NULL CONSTRAINT DF_WagonEvents_CreatedAt DEFAULT(SYSUTCDATETIME()),
        UpdatedAt datetime2 NULL,
        Description nvarchar(max) NULL,
        RowVersion rowversion NOT NULL
    );
    CREATE INDEX IX_WagonEvents_EventDate ON dbo.WagonEvents(EventDate);
    CREATE INDEX IX_WagonEvents_WagonNumber ON dbo.WagonEvents(WagonNumber);
    CREATE INDEX IX_WagonEvents_Status_SubStatus ON dbo.WagonEvents(Status, StatusSub1, StatusSub2, StatusSub3);
    CREATE INDEX IX_WagonEvents_CompanyContractor_Role ON dbo.WagonEvents(CompanyContractor, CompanyContractorRole);
    CREATE INDEX IX_WagonEvents_Route_Stations ON dbo.WagonEvents(RouteCode, FromStation, ToStation);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.WagonTypes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WagonTypes (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_WagonTypes PRIMARY KEY,
        Title nvarchar(100) NOT NULL,
        IsActive bit NOT NULL CONSTRAINT DF_WagonTypes_IsActive DEFAULT(1),
        CreatedAt datetime2 NOT NULL CONSTRAINT DF_WagonTypes_CreatedAt DEFAULT(SYSUTCDATETIME()),
        UpdatedAt datetime2 NULL
    );
    CREATE UNIQUE INDEX IX_WagonTypes_Title ON dbo.WagonTypes(Title);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.Wagons', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Wagons (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Wagons PRIMARY KEY,
        WagonNumber nvarchar(50) NOT NULL,
        WagonTypeId int NULL,
        IsActive bit NOT NULL CONSTRAINT DF_Wagons_IsActive DEFAULT(1),
        CreatedAt datetime2 NOT NULL CONSTRAINT DF_Wagons_CreatedAt DEFAULT(SYSUTCDATETIME()),
        UpdatedAt datetime2 NULL,
        CONSTRAINT FK_Wagons_WagonTypes_WagonTypeId FOREIGN KEY (WagonTypeId) REFERENCES dbo.WagonTypes(Id) ON DELETE SET NULL
    );
    CREATE UNIQUE INDEX IX_Wagons_WagonNumber ON dbo.Wagons(WagonNumber);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.StatusLevel1', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StatusLevel1 (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_StatusLevel1 PRIMARY KEY,
        Status nvarchar(50) NOT NULL,
        Title nvarchar(100) NOT NULL,
        IsActive bit NOT NULL CONSTRAINT DF_StatusLevel1_IsActive DEFAULT(1),
        CreatedAt datetime2 NOT NULL CONSTRAINT DF_StatusLevel1_CreatedAt DEFAULT(SYSUTCDATETIME()),
        UpdatedAt datetime2 NULL
    );
    CREATE UNIQUE INDEX IX_StatusLevel1_Status_Title ON dbo.StatusLevel1(Status, Title);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.StatusLevel2', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StatusLevel2 (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_StatusLevel2 PRIMARY KEY,
        Title nvarchar(100) NOT NULL,
        StatusLevel1Id int NOT NULL,
        IsActive bit NOT NULL CONSTRAINT DF_StatusLevel2_IsActive DEFAULT(1),
        CreatedAt datetime2 NOT NULL CONSTRAINT DF_StatusLevel2_CreatedAt DEFAULT(SYSUTCDATETIME()),
        UpdatedAt datetime2 NULL,
        CONSTRAINT FK_StatusLevel2_StatusLevel1_StatusLevel1Id FOREIGN KEY (StatusLevel1Id) REFERENCES dbo.StatusLevel1(Id)
    );
    CREATE UNIQUE INDEX IX_StatusLevel2_StatusLevel1Id_Title ON dbo.StatusLevel2(StatusLevel1Id, Title);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.StatusLevel3', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StatusLevel3 (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_StatusLevel3 PRIMARY KEY,
        Title nvarchar(100) NOT NULL,
        StatusLevel2Id int NOT NULL,
        IsActive bit NOT NULL CONSTRAINT DF_StatusLevel3_IsActive DEFAULT(1),
        CreatedAt datetime2 NOT NULL CONSTRAINT DF_StatusLevel3_CreatedAt DEFAULT(SYSUTCDATETIME()),
        UpdatedAt datetime2 NULL,
        CONSTRAINT FK_StatusLevel3_StatusLevel2_StatusLevel2Id FOREIGN KEY (StatusLevel2Id) REFERENCES dbo.StatusLevel2(Id)
    );
    CREATE UNIQUE INDEX IX_StatusLevel3_StatusLevel2Id_Title ON dbo.StatusLevel3(StatusLevel2Id, Title);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.Stations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Stations (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Stations PRIMARY KEY,
        Title nvarchar(100) NOT NULL,
        Code nvarchar(50) NULL,
        IsActive bit NOT NULL CONSTRAINT DF_Stations_IsActive DEFAULT(1),
        CreatedAt datetime2 NOT NULL CONSTRAINT DF_Stations_CreatedAt DEFAULT(SYSUTCDATETIME()),
        UpdatedAt datetime2 NULL
    );
    CREATE UNIQUE INDEX IX_Stations_Title ON dbo.Stations(Title);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.Routes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Routes (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Routes PRIMARY KEY,
        RouteCode int NOT NULL,
        FromStationId int NOT NULL,
        ToStationId int NOT NULL,
        DistanceKm int NOT NULL,
        IsActive bit NOT NULL CONSTRAINT DF_Routes_IsActive DEFAULT(1),
        CreatedAt datetime2 NOT NULL CONSTRAINT DF_Routes_CreatedAt DEFAULT(SYSUTCDATETIME()),
        UpdatedAt datetime2 NULL,
        CONSTRAINT FK_Routes_Stations_FromStationId FOREIGN KEY (FromStationId) REFERENCES dbo.Stations(Id),
        CONSTRAINT FK_Routes_Stations_ToStationId FOREIGN KEY (ToStationId) REFERENCES dbo.Stations(Id),
        CONSTRAINT CK_Routes_DistanceKm CHECK (DistanceKm > 0),
        CONSTRAINT CK_Routes_Stations_Different CHECK (FromStationId <> ToStationId)
    );
    CREATE UNIQUE INDEX IX_Routes_RouteCode ON dbo.Routes(RouteCode);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.Contractors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Contractors (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Contractors PRIMARY KEY,
        Title nvarchar(200) NOT NULL,
        IsActive bit NOT NULL CONSTRAINT DF_Contractors_IsActive DEFAULT(1),
        CreatedAt datetime2 NOT NULL CONSTRAINT DF_Contractors_CreatedAt DEFAULT(SYSUTCDATETIME()),
        UpdatedAt datetime2 NULL
    );
    CREATE UNIQUE INDEX IX_Contractors_Title ON dbo.Contractors(Title);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.CompanyRoles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CompanyRoles (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_CompanyRoles PRIMARY KEY,
        Title nvarchar(100) NOT NULL,
        IsActive bit NOT NULL CONSTRAINT DF_CompanyRoles_IsActive DEFAULT(1),
        CreatedAt datetime2 NOT NULL CONSTRAINT DF_CompanyRoles_CreatedAt DEFAULT(SYSUTCDATETIME()),
        UpdatedAt datetime2 NULL
    );
    CREATE UNIQUE INDEX IX_CompanyRoles_Title ON dbo.CompanyRoles(Title);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.ExactLocations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExactLocations (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ExactLocations PRIMARY KEY,
        Title nvarchar(150) NOT NULL,
        IsActive bit NOT NULL CONSTRAINT DF_ExactLocations_IsActive DEFAULT(1),
        CreatedAt datetime2 NOT NULL CONSTRAINT DF_ExactLocations_CreatedAt DEFAULT(SYSUTCDATETIME()),
        UpdatedAt datetime2 NULL
    );
    CREATE UNIQUE INDEX IX_ExactLocations_Title ON dbo.ExactLocations(Title);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.SampleDataRuns', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SampleDataRuns (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SampleDataRuns PRIMARY KEY,
        SeedKey nvarchar(100) NOT NULL,
        PersianYear int NOT NULL,
        Description nvarchar(500) NULL,
        CreatedAt datetime2 NOT NULL,
        CreatedBy nvarchar(100) NULL
    );
    CREATE UNIQUE INDEX IX_SampleDataRuns_SeedKey ON dbo.SampleDataRuns(SeedKey);
END
""";

        foreach (var column in GetWagonEventColumns())
            yield return column;
    }

    private static IEnumerable<string> GetWagonEventColumns()
    {
        var columns = new Dictionary<string, string>
        {
            ["WagonId"] = "int NULL",
            ["WagonTypeId"] = "int NULL",
            ["StatusLevel1Id"] = "int NULL",
            ["StatusLevel2Id"] = "int NULL",
            ["StatusLevel3Id"] = "int NULL",
            ["RouteId"] = "int NULL",
            ["FromStationId"] = "int NULL",
            ["ToStationId"] = "int NULL",
            ["ContractorId"] = "int NULL",
            ["CompanyRoleId"] = "int NULL",
            ["ExactLocationId"] = "int NULL"
        };

        foreach (var (name, type) in columns)
        {
            yield return $"""
IF OBJECT_ID(N'dbo.WagonEvents', N'U') IS NOT NULL AND COL_LENGTH('dbo.WagonEvents', '{name}') IS NULL
BEGIN
    ALTER TABLE dbo.WagonEvents ADD {name} {type};
END
""";
        }
    }
}
