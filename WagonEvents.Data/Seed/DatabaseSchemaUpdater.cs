using Microsoft.EntityFrameworkCore;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Seed;

public static class DatabaseSchemaUpdater
{
    public static IReadOnlyList<string> GetSqlServerCommands() => GetCommands().ToList();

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

        foreach (var command in GetPlanningCommands())
            yield return command;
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

    private static IEnumerable<string> GetPlanningCommands()
    {
        foreach (var column in new Dictionary<string, string>
        {
            ["OwnershipType"] = "nvarchar(50) NOT NULL CONSTRAINT DF_Wagons_OwnershipType DEFAULT(N'ملکی')",
            ["OwnerCompanySnapshot"] = "nvarchar(200) NOT NULL CONSTRAINT DF_Wagons_OwnerCompanySnapshot DEFAULT(N'نورالرضا')"
        })
        {
            yield return $"""
IF OBJECT_ID(N'dbo.Wagons', N'U') IS NOT NULL AND COL_LENGTH('dbo.Wagons', '{column.Key}') IS NULL
BEGIN
    ALTER TABLE dbo.Wagons ADD {column.Key} {column.Value};
END
""";
        }

        yield return """
IF OBJECT_ID(N'dbo.RailwayMovementRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RailwayMovementRequests (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_RailwayMovementRequests PRIMARY KEY,
        RequestDate date NOT NULL,
        TrainNumber nvarchar(50) NOT NULL,
        RouteId int NOT NULL,
        RouteCode int NOT NULL,
        FromStationId int NOT NULL,
        ToStationId int NOT NULL,
        FromStationSnapshot nvarchar(100) NOT NULL,
        ToStationSnapshot nvarchar(100) NOT NULL,
        DistanceKm int NOT NULL,
        DepartureTime time NOT NULL,
        ArrivalTime time NULL,
        ArrivalDayOffset int NOT NULL CONSTRAINT DF_RailwayMovementRequests_ArrivalDayOffset DEFAULT(0),
        RequiredWagonCount int NOT NULL,
        RequiredWagonTypeId int NULL,
        RequiredWagonTypeSnapshot nvarchar(100) NULL,
        RequestType nvarchar(50) NOT NULL,
        RequestStatus nvarchar(50) NOT NULL,
        CreatedAt datetime2 NOT NULL,
        CreatedBy nvarchar(100) NULL,
        Description nvarchar(max) NULL
    );
    CREATE INDEX IX_RailwayMovementRequests_Date_Train_Route ON dbo.RailwayMovementRequests(RequestDate, TrainNumber, RouteId);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.MovementPrograms', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovementPrograms (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_MovementPrograms PRIMARY KEY,
        Title nvarchar(200) NOT NULL,
        ProgramType nvarchar(50) NOT NULL,
        StartDate date NULL,
        EndDate date NULL,
        SingleDate date NULL,
        IntervalDays int NULL,
        SelectedWeekDays nvarchar(100) NULL,
        OperatorContractorId int NULL,
        OperatorContractorSnapshot nvarchar(200) NULL,
        ProgramStatus nvarchar(50) NOT NULL,
        CreatedAt datetime2 NOT NULL,
        CreatedBy nvarchar(100) NULL,
        Description nvarchar(max) NULL
    );
END
""";

        yield return """
IF OBJECT_ID(N'dbo.MovementProgramDates', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovementProgramDates (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_MovementProgramDates PRIMARY KEY,
        MovementProgramId int NOT NULL,
        DateValue date NOT NULL,
        DateType nvarchar(50) NOT NULL,
        CreatedAt datetime2 NOT NULL,
        CONSTRAINT FK_MovementProgramDates_MovementPrograms FOREIGN KEY (MovementProgramId) REFERENCES dbo.MovementPrograms(Id) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX IX_MovementProgramDates_Unique ON dbo.MovementProgramDates(MovementProgramId, DateValue, DateType);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.MovementProgramLegs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovementProgramLegs (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_MovementProgramLegs PRIMARY KEY,
        MovementProgramId int NOT NULL,
        SequenceNo int NOT NULL,
        TrainNumber nvarchar(50) NOT NULL,
        RouteId int NOT NULL,
        RouteCode int NOT NULL,
        FromStationId int NOT NULL,
        ToStationId int NOT NULL,
        FromStationSnapshot nvarchar(100) NOT NULL,
        ToStationSnapshot nvarchar(100) NOT NULL,
        DistanceKm int NOT NULL,
        DepartureDayOffset int NOT NULL CONSTRAINT DF_MovementProgramLegs_DepartureDayOffset DEFAULT(0),
        DepartureTime time NOT NULL,
        ArrivalDayOffset int NOT NULL CONSTRAINT DF_MovementProgramLegs_ArrivalDayOffset DEFAULT(0),
        ArrivalTime time NOT NULL,
        MovementStatusType nvarchar(50) NOT NULL,
        CONSTRAINT FK_MovementProgramLegs_MovementPrograms FOREIGN KEY (MovementProgramId) REFERENCES dbo.MovementPrograms(Id) ON DELETE CASCADE
    );
END
""";

        yield return """
IF OBJECT_ID(N'dbo.MovementProgramWagons', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovementProgramWagons (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_MovementProgramWagons PRIMARY KEY,
        MovementProgramId int NOT NULL,
        WagonId int NOT NULL,
        WagonNumberSnapshot nvarchar(50) NOT NULL,
        WagonTypeSnapshot nvarchar(100) NULL,
        ActiveFromDate date NULL,
        ActiveToDate date NULL,
        IsActive bit NOT NULL CONSTRAINT DF_MovementProgramWagons_IsActive DEFAULT(1),
        CONSTRAINT FK_MovementProgramWagons_MovementPrograms FOREIGN KEY (MovementProgramId) REFERENCES dbo.MovementPrograms(Id) ON DELETE CASCADE
    );
END
""";

        yield return """
IF OBJECT_ID(N'dbo.MovementPlans', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovementPlans (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_MovementPlans PRIMARY KEY,
        MovementProgramId int NULL,
        RailwayMovementRequestId int NULL,
        MovementProgramLegId int NULL,
        PlanDate date NOT NULL,
        BaseDate date NULL,
        WagonId int NOT NULL,
        WagonNumberSnapshot nvarchar(50) NOT NULL,
        WagonTypeSnapshot nvarchar(100) NULL,
        TrainNumber nvarchar(50) NOT NULL,
        RouteId int NOT NULL,
        RouteCode int NOT NULL,
        FromStationId int NOT NULL,
        ToStationId int NOT NULL,
        FromStationSnapshot nvarchar(100) NOT NULL,
        ToStationSnapshot nvarchar(100) NOT NULL,
        DistanceKm int NOT NULL,
        DepartureDate date NOT NULL,
        DepartureTime time NOT NULL,
        ArrivalDate date NULL,
        ArrivalTime time NULL,
        ContractorId int NULL,
        ContractorSnapshot nvarchar(200) NULL,
        MovementStatusType nvarchar(50) NOT NULL,
        AllocationType nvarchar(50) NOT NULL CONSTRAINT DF_MovementPlans_AllocationType DEFAULT(N'اصلی'),
        PlanStatus nvarchar(50) NOT NULL,
        IsConfirmed bit NOT NULL CONSTRAINT DF_MovementPlans_IsConfirmed DEFAULT(0),
        IsConvertedToEvent bit NOT NULL CONSTRAINT DF_MovementPlans_IsConvertedToEvent DEFAULT(0),
        ConvertedEventId int NULL,
        CreatedAt datetime2 NOT NULL,
        CreatedBy nvarchar(100) NULL,
        Description nvarchar(max) NULL
    );
    CREATE INDEX IX_MovementPlans_Date_Wagon_Train_Route ON dbo.MovementPlans(PlanDate, WagonId, TrainNumber, RouteId);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.MovementPlanExceptions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovementPlanExceptions (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_MovementPlanExceptions PRIMARY KEY,
        MovementPlanId int NOT NULL,
        ExceptionType nvarchar(100) NOT NULL,
        OldValue nvarchar(500) NULL,
        NewValue nvarchar(500) NULL,
        Description nvarchar(max) NULL,
        CreatedAt datetime2 NOT NULL,
        CreatedBy nvarchar(100) NULL
    );
END
""";

        yield return """
IF OBJECT_ID(N'dbo.FleetAllocations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.FleetAllocations (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_FleetAllocations PRIMARY KEY,
        RailwayMovementRequestId int NULL,
        MovementProgramId int NULL,
        MovementPlanId int NULL,
        WagonId int NOT NULL,
        WagonNumberSnapshot nvarchar(50) NOT NULL,
        WagonTypeSnapshot nvarchar(100) NULL,
        AllocationType nvarchar(50) NOT NULL,
        AllocationStatus nvarchar(50) NOT NULL,
        ReplacedWagonId int NULL,
        IsReserve bit NOT NULL CONSTRAINT DF_FleetAllocations_IsReserve DEFAULT(0),
        IsReplacement bit NOT NULL CONSTRAINT DF_FleetAllocations_IsReplacement DEFAULT(0),
        CreatedAt datetime2 NOT NULL,
        CreatedBy nvarchar(100) NULL,
        Description nvarchar(max) NULL
    );
END
""";

        yield return """
IF OBJECT_ID(N'dbo.RentalTypes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RentalTypes (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_RentalTypes PRIMARY KEY,
        Title nvarchar(100) NOT NULL,
        Direction nvarchar(50) NOT NULL,
        IsActive bit NOT NULL CONSTRAINT DF_RentalTypes_IsActive DEFAULT(1),
        CreatedAt datetime2 NOT NULL,
        UpdatedAt datetime2 NULL
    );
    CREATE UNIQUE INDEX IX_RentalTypes_Title_Direction ON dbo.RentalTypes(Title, Direction);
END
""";

        yield return """
IF OBJECT_ID(N'dbo.WagonRentalPlans', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WagonRentalPlans (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_WagonRentalPlans PRIMARY KEY,
        RentalDirection nvarchar(50) NOT NULL,
        RentalTypeId int NULL,
        RentalTypeSnapshot nvarchar(100) NOT NULL,
        WagonId int NULL,
        WagonNumberSnapshot nvarchar(50) NOT NULL,
        WagonTypeSnapshot nvarchar(100) NULL,
        OwnerCompanyId int NULL,
        OwnerCompanySnapshot nvarchar(200) NULL,
        RenterCompanyId int NULL,
        RenterCompanySnapshot nvarchar(200) NULL,
        StartDate date NOT NULL,
        EndDate date NOT NULL,
        RouteId int NULL,
        RouteCode int NULL,
        FromStationId int NULL,
        ToStationId int NULL,
        FromStationSnapshot nvarchar(100) NULL,
        ToStationSnapshot nvarchar(100) NULL,
        DistanceKm int NOT NULL CONSTRAINT DF_WagonRentalPlans_DistanceKm DEFAULT(0),
        TrainNumber nvarchar(50) NULL,
        RentalStatus nvarchar(50) NOT NULL,
        IsConvertedToEvent bit NOT NULL CONSTRAINT DF_WagonRentalPlans_IsConvertedToEvent DEFAULT(0),
        ConvertedEventId int NULL,
        CreatedAt datetime2 NOT NULL,
        CreatedBy nvarchar(100) NULL,
        Description nvarchar(max) NULL
    );
END
""";

        yield return """
IF OBJECT_ID(N'dbo.WagonMaintenancePlans', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WagonMaintenancePlans (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_WagonMaintenancePlans PRIMARY KEY,
        WagonId int NOT NULL,
        WagonNumberSnapshot nvarchar(50) NOT NULL,
        WagonTypeSnapshot nvarchar(100) NULL,
        MaintenanceType nvarchar(50) NOT NULL,
        StatusSub1 nvarchar(100) NOT NULL,
        StatusSub2 nvarchar(100) NOT NULL,
        StatusSub3 nvarchar(100) NOT NULL,
        StartDate date NOT NULL,
        EndDate date NOT NULL,
        Location1 nvarchar(100) NULL,
        Location2 nvarchar(100) NULL,
        Location3 nvarchar(100) NULL,
        ContractorId int NULL,
        ContractorSnapshot nvarchar(200) NULL,
        MaintenanceStatus nvarchar(50) NOT NULL,
        IsConvertedToEvent bit NOT NULL CONSTRAINT DF_WagonMaintenancePlans_IsConvertedToEvent DEFAULT(0),
        ConvertedEventId int NULL,
        CreatedAt datetime2 NOT NULL,
        CreatedBy nvarchar(100) NULL,
        Description nvarchar(max) NULL
    );
END
""";

        yield return """
IF OBJECT_ID(N'dbo.WagonDetachments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WagonDetachments (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_WagonDetachments PRIMARY KEY,
        FleetAllocationId int NULL,
        MovementPlanId int NULL,
        WagonId int NOT NULL,
        WagonNumberSnapshot nvarchar(50) NOT NULL,
        DetachDate date NOT NULL,
        DetachStationId int NULL,
        DetachStationSnapshot nvarchar(100) NULL,
        DetachLocation nvarchar(200) NULL,
        DetachReason nvarchar(200) NOT NULL,
        IsPlanned bit NOT NULL CONSTRAINT DF_WagonDetachments_IsPlanned DEFAULT(0),
        ReplacementWagonId int NULL,
        ReplacementWagonNumberSnapshot nvarchar(50) NULL,
        CreatedStopEventId int NULL,
        CreatedReplacementEventId int NULL,
        CreatedAt datetime2 NOT NULL,
        CreatedBy nvarchar(100) NULL,
        Description nvarchar(max) NULL
    );
END
""";

        foreach (var command in GetPlanningColumnCommands())
            yield return command;

        foreach (var command in GetPlanningIndexCommands())
            yield return command;
    }

    private static IEnumerable<string> GetPlanningColumnCommands()
    {
        var tables = new Dictionary<string, Dictionary<string, string>>
        {
            ["RailwayMovementRequests"] = new()
            {
                ["RequestDate"] = "date NOT NULL CONSTRAINT DF_RailwayMovementRequests_RequestDate DEFAULT(CONVERT(date, SYSUTCDATETIME()))",
                ["TrainNumber"] = "nvarchar(50) NOT NULL CONSTRAINT DF_RailwayMovementRequests_TrainNumber DEFAULT(N'')",
                ["RouteId"] = "int NOT NULL CONSTRAINT DF_RailwayMovementRequests_RouteId DEFAULT(0)",
                ["RouteCode"] = "int NOT NULL CONSTRAINT DF_RailwayMovementRequests_RouteCode DEFAULT(0)",
                ["FromStationId"] = "int NOT NULL CONSTRAINT DF_RailwayMovementRequests_FromStationId DEFAULT(0)",
                ["ToStationId"] = "int NOT NULL CONSTRAINT DF_RailwayMovementRequests_ToStationId DEFAULT(0)",
                ["FromStationSnapshot"] = "nvarchar(100) NOT NULL CONSTRAINT DF_RailwayMovementRequests_FromStationSnapshot DEFAULT(N'')",
                ["ToStationSnapshot"] = "nvarchar(100) NOT NULL CONSTRAINT DF_RailwayMovementRequests_ToStationSnapshot DEFAULT(N'')",
                ["DistanceKm"] = "int NOT NULL CONSTRAINT DF_RailwayMovementRequests_DistanceKm DEFAULT(0)",
                ["DepartureTime"] = "time NOT NULL CONSTRAINT DF_RailwayMovementRequests_DepartureTime DEFAULT('00:00:00')",
                ["ArrivalTime"] = "time NULL",
                ["ArrivalDayOffset"] = "int NOT NULL CONSTRAINT DF_RailwayMovementRequests_ArrivalDayOffset2 DEFAULT(0)",
                ["RequiredWagonCount"] = "int NOT NULL CONSTRAINT DF_RailwayMovementRequests_RequiredWagonCount DEFAULT(1)",
                ["RequiredWagonTypeId"] = "int NULL",
                ["RequiredWagonTypeSnapshot"] = "nvarchar(100) NULL",
                ["RequestType"] = "nvarchar(50) NOT NULL CONSTRAINT DF_RailwayMovementRequests_RequestType DEFAULT(N'عادی')",
                ["RequestStatus"] = "nvarchar(50) NOT NULL CONSTRAINT DF_RailwayMovementRequests_RequestStatus DEFAULT(N'دریافت شده')",
                ["CreatedAt"] = "datetime2 NOT NULL CONSTRAINT DF_RailwayMovementRequests_CreatedAt DEFAULT(SYSUTCDATETIME())",
                ["CreatedBy"] = "nvarchar(100) NULL",
                ["Description"] = "nvarchar(max) NULL"
            },
            ["MovementPrograms"] = new()
            {
                ["Title"] = "nvarchar(200) NOT NULL CONSTRAINT DF_MovementPrograms_Title DEFAULT(N'')",
                ["ProgramType"] = "nvarchar(50) NOT NULL CONSTRAINT DF_MovementPrograms_ProgramType DEFAULT(N'SingleDate')",
                ["StartDate"] = "date NULL",
                ["EndDate"] = "date NULL",
                ["SingleDate"] = "date NULL",
                ["IntervalDays"] = "int NULL",
                ["SelectedWeekDays"] = "nvarchar(100) NULL",
                ["OperatorContractorId"] = "int NULL",
                ["OperatorContractorSnapshot"] = "nvarchar(200) NULL",
                ["ProgramStatus"] = "nvarchar(50) NOT NULL CONSTRAINT DF_MovementPrograms_ProgramStatus DEFAULT(N'پیشنهادی')",
                ["CreatedAt"] = "datetime2 NOT NULL CONSTRAINT DF_MovementPrograms_CreatedAt DEFAULT(SYSUTCDATETIME())",
                ["CreatedBy"] = "nvarchar(100) NULL",
                ["Description"] = "nvarchar(max) NULL"
            },
            ["MovementProgramDates"] = new()
            {
                ["MovementProgramId"] = "int NOT NULL CONSTRAINT DF_MovementProgramDates_MovementProgramId DEFAULT(0)",
                ["DateValue"] = "date NOT NULL CONSTRAINT DF_MovementProgramDates_DateValue DEFAULT(CONVERT(date, SYSUTCDATETIME()))",
                ["DateType"] = "nvarchar(50) NOT NULL CONSTRAINT DF_MovementProgramDates_DateType DEFAULT(N'Selected')",
                ["CreatedAt"] = "datetime2 NOT NULL CONSTRAINT DF_MovementProgramDates_CreatedAt DEFAULT(SYSUTCDATETIME())"
            },
            ["MovementProgramLegs"] = new()
            {
                ["MovementProgramId"] = "int NOT NULL CONSTRAINT DF_MovementProgramLegs_MovementProgramId DEFAULT(0)",
                ["SequenceNo"] = "int NOT NULL CONSTRAINT DF_MovementProgramLegs_SequenceNo DEFAULT(1)",
                ["TrainNumber"] = "nvarchar(50) NOT NULL CONSTRAINT DF_MovementProgramLegs_TrainNumber DEFAULT(N'')",
                ["RouteId"] = "int NOT NULL CONSTRAINT DF_MovementProgramLegs_RouteId DEFAULT(0)",
                ["RouteCode"] = "int NOT NULL CONSTRAINT DF_MovementProgramLegs_RouteCode DEFAULT(0)",
                ["FromStationId"] = "int NOT NULL CONSTRAINT DF_MovementProgramLegs_FromStationId DEFAULT(0)",
                ["ToStationId"] = "int NOT NULL CONSTRAINT DF_MovementProgramLegs_ToStationId DEFAULT(0)",
                ["FromStationSnapshot"] = "nvarchar(100) NOT NULL CONSTRAINT DF_MovementProgramLegs_FromStationSnapshot DEFAULT(N'')",
                ["ToStationSnapshot"] = "nvarchar(100) NOT NULL CONSTRAINT DF_MovementProgramLegs_ToStationSnapshot DEFAULT(N'')",
                ["DistanceKm"] = "int NOT NULL CONSTRAINT DF_MovementProgramLegs_DistanceKm DEFAULT(0)",
                ["DepartureDayOffset"] = "int NOT NULL CONSTRAINT DF_MovementProgramLegs_DepartureDayOffset2 DEFAULT(0)",
                ["DepartureTime"] = "time NOT NULL CONSTRAINT DF_MovementProgramLegs_DepartureTime DEFAULT('00:00:00')",
                ["ArrivalDayOffset"] = "int NOT NULL CONSTRAINT DF_MovementProgramLegs_ArrivalDayOffset2 DEFAULT(0)",
                ["ArrivalTime"] = "time NOT NULL CONSTRAINT DF_MovementProgramLegs_ArrivalTime DEFAULT('00:00:00')",
                ["MovementStatusType"] = "nvarchar(50) NOT NULL CONSTRAINT DF_MovementProgramLegs_MovementStatusType DEFAULT(N'فعال')"
            },
            ["MovementProgramWagons"] = new()
            {
                ["MovementProgramId"] = "int NOT NULL CONSTRAINT DF_MovementProgramWagons_MovementProgramId DEFAULT(0)",
                ["WagonId"] = "int NOT NULL CONSTRAINT DF_MovementProgramWagons_WagonId DEFAULT(0)",
                ["WagonNumberSnapshot"] = "nvarchar(50) NOT NULL CONSTRAINT DF_MovementProgramWagons_WagonNumberSnapshot DEFAULT(N'')",
                ["WagonTypeSnapshot"] = "nvarchar(100) NULL",
                ["ActiveFromDate"] = "date NULL",
                ["ActiveToDate"] = "date NULL",
                ["IsActive"] = "bit NOT NULL CONSTRAINT DF_MovementProgramWagons_IsActive2 DEFAULT(1)"
            },
            ["MovementPlans"] = new()
            {
                ["MovementProgramId"] = "int NULL",
                ["RailwayMovementRequestId"] = "int NULL",
                ["MovementProgramLegId"] = "int NULL",
                ["PlanDate"] = "date NOT NULL CONSTRAINT DF_MovementPlans_PlanDate DEFAULT(CONVERT(date, SYSUTCDATETIME()))",
                ["BaseDate"] = "date NULL",
                ["WagonId"] = "int NOT NULL CONSTRAINT DF_MovementPlans_WagonId DEFAULT(0)",
                ["WagonNumberSnapshot"] = "nvarchar(50) NOT NULL CONSTRAINT DF_MovementPlans_WagonNumberSnapshot DEFAULT(N'')",
                ["WagonTypeSnapshot"] = "nvarchar(100) NULL",
                ["TrainNumber"] = "nvarchar(50) NOT NULL CONSTRAINT DF_MovementPlans_TrainNumber DEFAULT(N'')",
                ["RouteId"] = "int NOT NULL CONSTRAINT DF_MovementPlans_RouteId DEFAULT(0)",
                ["RouteCode"] = "int NOT NULL CONSTRAINT DF_MovementPlans_RouteCode DEFAULT(0)",
                ["FromStationId"] = "int NOT NULL CONSTRAINT DF_MovementPlans_FromStationId DEFAULT(0)",
                ["ToStationId"] = "int NOT NULL CONSTRAINT DF_MovementPlans_ToStationId DEFAULT(0)",
                ["FromStationSnapshot"] = "nvarchar(100) NOT NULL CONSTRAINT DF_MovementPlans_FromStationSnapshot DEFAULT(N'')",
                ["ToStationSnapshot"] = "nvarchar(100) NOT NULL CONSTRAINT DF_MovementPlans_ToStationSnapshot DEFAULT(N'')",
                ["DistanceKm"] = "int NOT NULL CONSTRAINT DF_MovementPlans_DistanceKm DEFAULT(0)",
                ["DepartureDate"] = "date NOT NULL CONSTRAINT DF_MovementPlans_DepartureDate DEFAULT(CONVERT(date, SYSUTCDATETIME()))",
                ["DepartureTime"] = "time NOT NULL CONSTRAINT DF_MovementPlans_DepartureTime DEFAULT('00:00:00')",
                ["ArrivalDate"] = "date NULL",
                ["ArrivalTime"] = "time NULL",
                ["ContractorId"] = "int NULL",
                ["ContractorSnapshot"] = "nvarchar(200) NULL",
                ["MovementStatusType"] = "nvarchar(50) NOT NULL CONSTRAINT DF_MovementPlans_MovementStatusType DEFAULT(N'فعال')",
                ["AllocationType"] = "nvarchar(50) NOT NULL CONSTRAINT DF_MovementPlans_AllocationType2 DEFAULT(N'اصلی')",
                ["PlanStatus"] = "nvarchar(50) NOT NULL CONSTRAINT DF_MovementPlans_PlanStatus DEFAULT(N'پیشنهادی')",
                ["IsConfirmed"] = "bit NOT NULL CONSTRAINT DF_MovementPlans_IsConfirmed2 DEFAULT(0)",
                ["IsConvertedToEvent"] = "bit NOT NULL CONSTRAINT DF_MovementPlans_IsConvertedToEvent2 DEFAULT(0)",
                ["ConvertedEventId"] = "int NULL",
                ["CreatedAt"] = "datetime2 NOT NULL CONSTRAINT DF_MovementPlans_CreatedAt DEFAULT(SYSUTCDATETIME())",
                ["CreatedBy"] = "nvarchar(100) NULL",
                ["Description"] = "nvarchar(max) NULL"
            },
            ["MovementPlanExceptions"] = new()
            {
                ["MovementPlanId"] = "int NOT NULL CONSTRAINT DF_MovementPlanExceptions_MovementPlanId DEFAULT(0)",
                ["ExceptionType"] = "nvarchar(100) NOT NULL CONSTRAINT DF_MovementPlanExceptions_ExceptionType DEFAULT(N'')",
                ["OldValue"] = "nvarchar(500) NULL",
                ["NewValue"] = "nvarchar(500) NULL",
                ["Description"] = "nvarchar(max) NULL",
                ["CreatedAt"] = "datetime2 NOT NULL CONSTRAINT DF_MovementPlanExceptions_CreatedAt DEFAULT(SYSUTCDATETIME())",
                ["CreatedBy"] = "nvarchar(100) NULL"
            },
            ["FleetAllocations"] = new()
            {
                ["RailwayMovementRequestId"] = "int NULL",
                ["MovementProgramId"] = "int NULL",
                ["MovementPlanId"] = "int NULL",
                ["WagonId"] = "int NOT NULL CONSTRAINT DF_FleetAllocations_WagonId DEFAULT(0)",
                ["WagonNumberSnapshot"] = "nvarchar(50) NOT NULL CONSTRAINT DF_FleetAllocations_WagonNumberSnapshot DEFAULT(N'')",
                ["WagonTypeSnapshot"] = "nvarchar(100) NULL",
                ["AllocationType"] = "nvarchar(50) NOT NULL CONSTRAINT DF_FleetAllocations_AllocationType DEFAULT(N'اصلی')",
                ["AllocationStatus"] = "nvarchar(50) NOT NULL CONSTRAINT DF_FleetAllocations_AllocationStatus DEFAULT(N'پیشنهادی')",
                ["ReplacedWagonId"] = "int NULL",
                ["IsReserve"] = "bit NOT NULL CONSTRAINT DF_FleetAllocations_IsReserve2 DEFAULT(0)",
                ["IsReplacement"] = "bit NOT NULL CONSTRAINT DF_FleetAllocations_IsReplacement2 DEFAULT(0)",
                ["CreatedAt"] = "datetime2 NOT NULL CONSTRAINT DF_FleetAllocations_CreatedAt DEFAULT(SYSUTCDATETIME())",
                ["CreatedBy"] = "nvarchar(100) NULL",
                ["Description"] = "nvarchar(max) NULL"
            },
            ["RentalTypes"] = new()
            {
                ["Title"] = "nvarchar(100) NOT NULL CONSTRAINT DF_RentalTypes_Title DEFAULT(N'')",
                ["Direction"] = "nvarchar(50) NOT NULL CONSTRAINT DF_RentalTypes_Direction DEFAULT(N'In')",
                ["IsActive"] = "bit NOT NULL CONSTRAINT DF_RentalTypes_IsActive2 DEFAULT(1)",
                ["CreatedAt"] = "datetime2 NOT NULL CONSTRAINT DF_RentalTypes_CreatedAt DEFAULT(SYSUTCDATETIME())",
                ["UpdatedAt"] = "datetime2 NULL"
            },
            ["WagonRentalPlans"] = new()
            {
                ["RentalDirection"] = "nvarchar(50) NOT NULL CONSTRAINT DF_WagonRentalPlans_RentalDirection DEFAULT(N'In')",
                ["RentalTypeId"] = "int NULL",
                ["RentalTypeSnapshot"] = "nvarchar(100) NOT NULL CONSTRAINT DF_WagonRentalPlans_RentalTypeSnapshot DEFAULT(N'')",
                ["WagonId"] = "int NULL",
                ["WagonNumberSnapshot"] = "nvarchar(50) NOT NULL CONSTRAINT DF_WagonRentalPlans_WagonNumberSnapshot DEFAULT(N'')",
                ["WagonTypeSnapshot"] = "nvarchar(100) NULL",
                ["OwnerCompanyId"] = "int NULL",
                ["OwnerCompanySnapshot"] = "nvarchar(200) NULL",
                ["RenterCompanyId"] = "int NULL",
                ["RenterCompanySnapshot"] = "nvarchar(200) NULL",
                ["StartDate"] = "date NOT NULL CONSTRAINT DF_WagonRentalPlans_StartDate DEFAULT(CONVERT(date, SYSUTCDATETIME()))",
                ["EndDate"] = "date NOT NULL CONSTRAINT DF_WagonRentalPlans_EndDate DEFAULT(CONVERT(date, SYSUTCDATETIME()))",
                ["RouteId"] = "int NULL",
                ["RouteCode"] = "int NULL",
                ["FromStationId"] = "int NULL",
                ["ToStationId"] = "int NULL",
                ["FromStationSnapshot"] = "nvarchar(100) NULL",
                ["ToStationSnapshot"] = "nvarchar(100) NULL",
                ["DistanceKm"] = "int NOT NULL CONSTRAINT DF_WagonRentalPlans_DistanceKm2 DEFAULT(0)",
                ["TrainNumber"] = "nvarchar(50) NULL",
                ["RentalStatus"] = "nvarchar(50) NOT NULL CONSTRAINT DF_WagonRentalPlans_RentalStatus DEFAULT(N'پیشنهادی')",
                ["IsConvertedToEvent"] = "bit NOT NULL CONSTRAINT DF_WagonRentalPlans_IsConvertedToEvent2 DEFAULT(0)",
                ["ConvertedEventId"] = "int NULL",
                ["CreatedAt"] = "datetime2 NOT NULL CONSTRAINT DF_WagonRentalPlans_CreatedAt DEFAULT(SYSUTCDATETIME())",
                ["CreatedBy"] = "nvarchar(100) NULL",
                ["Description"] = "nvarchar(max) NULL"
            },
            ["WagonMaintenancePlans"] = new()
            {
                ["WagonId"] = "int NOT NULL CONSTRAINT DF_WagonMaintenancePlans_WagonId DEFAULT(0)",
                ["WagonNumberSnapshot"] = "nvarchar(50) NOT NULL CONSTRAINT DF_WagonMaintenancePlans_WagonNumberSnapshot DEFAULT(N'')",
                ["WagonTypeSnapshot"] = "nvarchar(100) NULL",
                ["MaintenanceType"] = "nvarchar(50) NOT NULL CONSTRAINT DF_WagonMaintenancePlans_MaintenanceType DEFAULT(N'برنامه‌ای')",
                ["StatusSub1"] = "nvarchar(100) NOT NULL CONSTRAINT DF_WagonMaintenancePlans_StatusSub1 DEFAULT(N'فنی')",
                ["StatusSub2"] = "nvarchar(100) NOT NULL CONSTRAINT DF_WagonMaintenancePlans_StatusSub2 DEFAULT(N'برنامه‌ای')",
                ["StatusSub3"] = "nvarchar(100) NOT NULL CONSTRAINT DF_WagonMaintenancePlans_StatusSub3 DEFAULT(N'تعمیرات')",
                ["StartDate"] = "date NOT NULL CONSTRAINT DF_WagonMaintenancePlans_StartDate DEFAULT(CONVERT(date, SYSUTCDATETIME()))",
                ["EndDate"] = "date NOT NULL CONSTRAINT DF_WagonMaintenancePlans_EndDate DEFAULT(CONVERT(date, SYSUTCDATETIME()))",
                ["Location1"] = "nvarchar(100) NULL",
                ["Location2"] = "nvarchar(100) NULL",
                ["Location3"] = "nvarchar(100) NULL",
                ["ContractorId"] = "int NULL",
                ["ContractorSnapshot"] = "nvarchar(200) NULL",
                ["MaintenanceStatus"] = "nvarchar(50) NOT NULL CONSTRAINT DF_WagonMaintenancePlans_MaintenanceStatus DEFAULT(N'برنامه‌ریزی‌شده')",
                ["IsConvertedToEvent"] = "bit NOT NULL CONSTRAINT DF_WagonMaintenancePlans_IsConvertedToEvent2 DEFAULT(0)",
                ["ConvertedEventId"] = "int NULL",
                ["CreatedAt"] = "datetime2 NOT NULL CONSTRAINT DF_WagonMaintenancePlans_CreatedAt DEFAULT(SYSUTCDATETIME())",
                ["CreatedBy"] = "nvarchar(100) NULL",
                ["Description"] = "nvarchar(max) NULL"
            },
            ["WagonDetachments"] = new()
            {
                ["FleetAllocationId"] = "int NULL",
                ["MovementPlanId"] = "int NULL",
                ["WagonId"] = "int NOT NULL CONSTRAINT DF_WagonDetachments_WagonId DEFAULT(0)",
                ["WagonNumberSnapshot"] = "nvarchar(50) NOT NULL CONSTRAINT DF_WagonDetachments_WagonNumberSnapshot DEFAULT(N'')",
                ["DetachDate"] = "date NOT NULL CONSTRAINT DF_WagonDetachments_DetachDate DEFAULT(CONVERT(date, SYSUTCDATETIME()))",
                ["DetachStationId"] = "int NULL",
                ["DetachStationSnapshot"] = "nvarchar(100) NULL",
                ["DetachLocation"] = "nvarchar(200) NULL",
                ["DetachReason"] = "nvarchar(200) NOT NULL CONSTRAINT DF_WagonDetachments_DetachReason DEFAULT(N'')",
                ["IsPlanned"] = "bit NOT NULL CONSTRAINT DF_WagonDetachments_IsPlanned2 DEFAULT(0)",
                ["ReplacementWagonId"] = "int NULL",
                ["ReplacementWagonNumberSnapshot"] = "nvarchar(50) NULL",
                ["CreatedStopEventId"] = "int NULL",
                ["CreatedReplacementEventId"] = "int NULL",
                ["CreatedAt"] = "datetime2 NOT NULL CONSTRAINT DF_WagonDetachments_CreatedAt DEFAULT(SYSUTCDATETIME())",
                ["CreatedBy"] = "nvarchar(100) NULL",
                ["Description"] = "nvarchar(max) NULL"
            }
        };

        foreach (var (table, columns) in tables)
        foreach (var (column, definition) in columns)
            yield return AddColumn(table, column, definition);
    }

    private static IEnumerable<string> GetPlanningIndexCommands()
    {
        yield return CreateIndex("RailwayMovementRequests", "IX_RailwayMovementRequests_RequestDate", "RequestDate");
        yield return CreateIndex("RailwayMovementRequests", "IX_RailwayMovementRequests_TrainNumber", "TrainNumber");
        yield return CreateIndex("RailwayMovementRequests", "IX_RailwayMovementRequests_RouteCode", "RouteCode");
        yield return CreateIndex("RailwayMovementRequests", "IX_RailwayMovementRequests_RequestStatus", "RequestStatus");

        yield return CreateIndex("MovementPrograms", "IX_MovementPrograms_ProgramType", "ProgramType");
        yield return CreateIndex("MovementPrograms", "IX_MovementPrograms_StartDate", "StartDate");
        yield return CreateIndex("MovementPrograms", "IX_MovementPrograms_EndDate", "EndDate");
        yield return CreateIndex("MovementPrograms", "IX_MovementPrograms_ProgramStatus", "ProgramStatus");

        yield return CreateIndex("MovementPlans", "IX_MovementPlans_PlanDate", "PlanDate");
        yield return CreateIndex("MovementPlans", "IX_MovementPlans_DepartureDate", "DepartureDate");
        yield return CreateIndex("MovementPlans", "IX_MovementPlans_WagonId", "WagonId");
        yield return CreateIndex("MovementPlans", "IX_MovementPlans_TrainNumber", "TrainNumber");
        yield return CreateIndex("MovementPlans", "IX_MovementPlans_RouteCode", "RouteCode");
        yield return CreateIndex("MovementPlans", "IX_MovementPlans_PlanStatus", "PlanStatus");
        yield return CreateIndex("MovementPlans", "IX_MovementPlans_IsConfirmed", "IsConfirmed");
        yield return CreateIndex("MovementPlans", "IX_MovementPlans_IsConvertedToEvent", "IsConvertedToEvent");

        yield return CreateIndex("FleetAllocations", "IX_FleetAllocations_WagonId", "WagonId");
        yield return CreateIndex("FleetAllocations", "IX_FleetAllocations_AllocationStatus", "AllocationStatus");
        yield return CreateIndex("FleetAllocations", "IX_FleetAllocations_AllocationType", "AllocationType");
        yield return CreateIndex("FleetAllocations", "IX_FleetAllocations_RailwayMovementRequestId", "RailwayMovementRequestId");
        yield return CreateIndex("FleetAllocations", "IX_FleetAllocations_MovementProgramId", "MovementProgramId");

        yield return CreateIndex("WagonRentalPlans", "IX_WagonRentalPlans_WagonId", "WagonId");
        yield return CreateIndex("WagonRentalPlans", "IX_WagonRentalPlans_RentalDirection", "RentalDirection");
        yield return CreateIndex("WagonRentalPlans", "IX_WagonRentalPlans_StartDate", "StartDate");
        yield return CreateIndex("WagonRentalPlans", "IX_WagonRentalPlans_EndDate", "EndDate");
        yield return CreateIndex("WagonRentalPlans", "IX_WagonRentalPlans_RentalStatus", "RentalStatus");

        yield return CreateIndex("WagonMaintenancePlans", "IX_WagonMaintenancePlans_WagonId", "WagonId");
        yield return CreateIndex("WagonMaintenancePlans", "IX_WagonMaintenancePlans_StartDate", "StartDate");
        yield return CreateIndex("WagonMaintenancePlans", "IX_WagonMaintenancePlans_EndDate", "EndDate");
        yield return CreateIndex("WagonMaintenancePlans", "IX_WagonMaintenancePlans_MaintenanceStatus", "MaintenanceStatus");

        yield return CreateIndex("WagonDetachments", "IX_WagonDetachments_WagonId", "WagonId");
        yield return CreateIndex("WagonDetachments", "IX_WagonDetachments_DetachDate", "DetachDate");
        yield return CreateIndex("WagonDetachments", "IX_WagonDetachments_ReplacementWagonId", "ReplacementWagonId");
    }

    private static string AddColumn(string table, string column, string definition) => $"""
IF OBJECT_ID(N'dbo.{table}', N'U') IS NOT NULL AND COL_LENGTH('dbo.{table}', '{column}') IS NULL
BEGIN
    ALTER TABLE dbo.{table} ADD {column} {definition};
END
""";

    private static string CreateIndex(string table, string indexName, string columns) => $"""
IF OBJECT_ID(N'dbo.{table}', N'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'{indexName}' AND object_id = OBJECT_ID(N'dbo.{table}'))
BEGIN
    CREATE INDEX {indexName} ON dbo.{table}({columns});
END
""";
}
