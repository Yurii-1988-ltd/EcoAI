using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoAI.Knowledge.Infrastrucre.Migrations
{
    /// <inheritdoc />
    public partial class add_entities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AverageExposureSamplingPointRequirements",
                schema: "knowledge",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Pollutant = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RequirementType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MinimumSamplingPoints = table.Column<int>(type: "int", nullable: false),
                    PopulationUnit = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ApplicabilityCondition = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CanCoincideWithSectionA = table.Column<bool>(type: "bit", nullable: false),
                    SourceDocument = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Annex = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Section = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Point = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ExtractedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExtractionVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AverageExposureSamplingPointRequirements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CriticalLevelSamplingPointRequirements",
                schema: "knowledge",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequirementType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PollutantGroup = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AreaPerSamplingPointKm2 = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    ApplicabilityCondition = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    AssessmentCondition = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    SpecialCondition = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    SourceDocument = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Annex = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Section = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Point = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ExtractedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExtractionVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CriticalLevelSamplingPointRequirements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RegulatoryStandards",
                schema: "knowledge",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Pollutant = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CasNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StandardType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AveragingPeriod = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AllowedExceedances = table.Column<int>(type: "int", nullable: true),
                    ComplianceDeadline = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SourceDocument = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Annex = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Section = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ProtectionObjective = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AveragingPeriodYears = table.Column<int>(type: "int", nullable: true),
                    AdditionalCondition = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ExtractedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExtractionVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegulatoryStandards", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SamplingPointRequirements",
                schema: "knowledge",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MeasurementType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PollutantGroup = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PopulationRange = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MinimumPopulationThousands = table.Column<int>(type: "int", nullable: true),
                    MaximumPopulationThousands = table.Column<int>(type: "int", nullable: true),
                    MinimumSamplingPoints = table.Column<int>(type: "int", nullable: true),
                    ReductionPercentage = table.Column<int>(type: "int", nullable: true),
                    AdditionalSamplingPointRule = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    SourceDocument = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Annex = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Section = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Point = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Table = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AdditionalCondition = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ExtractedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExtractionVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SamplingPointRequirements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SamplingPointRules",
                schema: "knowledge",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RuleType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    PollutantGroup = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LocationType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SourceDocument = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Annex = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Section = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Point = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AdditionalCondition = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ExtractedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExtractionVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SamplingPointRules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UltrafineParticleSamplingPointRequirements",
                schema: "knowledge",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequirementType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Pollutant = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MinimumSamplingPoints = table.Column<int>(type: "int", nullable: false),
                    PopulationPerSamplingPoint = table.Column<int>(type: "int", nullable: false),
                    MinimumPopulationThreshold = table.Column<int>(type: "int", nullable: false),
                    CanCoincideWithParticulateMatterOrNitrogenDioxide = table.Column<bool>(type: "bit", nullable: false),
                    LocationCondition = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ExclusionCondition = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    MeasurementCondition = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    SitingCondition = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    SourceDocument = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Annex = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Section = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Point = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ExtractedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExtractionVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UltrafineParticleSamplingPointRequirements", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AverageExposureSamplingPointRequirements_DocumentId",
                schema: "knowledge",
                table: "AverageExposureSamplingPointRequirements",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_AverageExposureSamplingPointRequirements_DocumentId_Pollutant_RequirementType",
                schema: "knowledge",
                table: "AverageExposureSamplingPointRequirements",
                columns: new[] { "DocumentId", "Pollutant", "RequirementType" });

            migrationBuilder.CreateIndex(
                name: "IX_CriticalLevelSamplingPointRequirements_DocumentId",
                schema: "knowledge",
                table: "CriticalLevelSamplingPointRequirements",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_CriticalLevelSamplingPointRequirements_DocumentId_RequirementType_PollutantGroup",
                schema: "knowledge",
                table: "CriticalLevelSamplingPointRequirements",
                columns: new[] { "DocumentId", "RequirementType", "PollutantGroup" });

            migrationBuilder.CreateIndex(
                name: "IX_RegulatoryStandards_DocumentId",
                schema: "knowledge",
                table: "RegulatoryStandards",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_RegulatoryStandards_DocumentId_Pollutant_StandardType",
                schema: "knowledge",
                table: "RegulatoryStandards",
                columns: new[] { "DocumentId", "Pollutant", "StandardType" });

            migrationBuilder.CreateIndex(
                name: "IX_SamplingPointRequirements_DocumentId",
                schema: "knowledge",
                table: "SamplingPointRequirements",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_SamplingPointRequirements_DocumentId_MeasurementType_PollutantGroup",
                schema: "knowledge",
                table: "SamplingPointRequirements",
                columns: new[] { "DocumentId", "MeasurementType", "PollutantGroup" });

            migrationBuilder.CreateIndex(
                name: "IX_SamplingPointRules_DocumentId",
                schema: "knowledge",
                table: "SamplingPointRules",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_SamplingPointRules_DocumentId_RuleType",
                schema: "knowledge",
                table: "SamplingPointRules",
                columns: new[] { "DocumentId", "RuleType" });

            migrationBuilder.CreateIndex(
                name: "IX_UltrafineParticleSamplingPointRequirements_DocumentId",
                schema: "knowledge",
                table: "UltrafineParticleSamplingPointRequirements",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_UltrafineParticleSamplingPointRequirements_DocumentId_RequirementType_Pollutant",
                schema: "knowledge",
                table: "UltrafineParticleSamplingPointRequirements",
                columns: new[] { "DocumentId", "RequirementType", "Pollutant" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AverageExposureSamplingPointRequirements",
                schema: "knowledge");

            migrationBuilder.DropTable(
                name: "CriticalLevelSamplingPointRequirements",
                schema: "knowledge");

            migrationBuilder.DropTable(
                name: "RegulatoryStandards",
                schema: "knowledge");

            migrationBuilder.DropTable(
                name: "SamplingPointRequirements",
                schema: "knowledge");

            migrationBuilder.DropTable(
                name: "SamplingPointRules",
                schema: "knowledge");

            migrationBuilder.DropTable(
                name: "UltrafineParticleSamplingPointRequirements",
                schema: "knowledge");
        }
    }
}
