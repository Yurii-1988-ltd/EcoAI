var builder = DistributedApplication.CreateBuilder(args);

// SQL Server — установленный на компьютере
var sql = builder.AddConnectionString("sql");

// Qdrant
var qdrant = builder.AddContainer("qdrant", "qdrant/qdrant")
    .WithHttpEndpoint(
        port: 16333,
        targetPort: 6333,
        name: "http")
    .WithEndpoint(
        port: 16334,
        targetPort: 6334,
        name: "grpc")
    .WithVolume("qdrant-data", "/qdrant/storage")
    .WithLifetime(ContainerLifetime.Persistent);

// API
var api = builder.AddDotnetProject(
        "ecoai-api",
        "../src/EcoAI.Api/EcoAI.Api.csproj")
    .WithReference(sql);

// Admin
builder.AddDotnetProject(
        "ecoai-admin",
        "../src/EcoAI.Admin/EcoAI.Admin.csproj")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();