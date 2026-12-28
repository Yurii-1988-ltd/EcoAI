using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoAI.Knowledge.Infrastrucre.Migrations
{
    /// <inheritdoc />
    public partial class LegalRequirement_entity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LegalRequirements",
                schema: "knowledge",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Article = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequirementType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SourceDocument = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    RelatedArticle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LegalReference = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ExtractedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExtractionVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LegalRequirements", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LegalRequirements_DocumentId",
                schema: "knowledge",
                table: "LegalRequirements",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_LegalRequirements_DocumentId_Article_RequirementType",
                schema: "knowledge",
                table: "LegalRequirements",
                columns: new[] { "DocumentId", "Article", "RequirementType" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LegalRequirements",
                schema: "knowledge");
        }
    }
}
