using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoAI.Knowledge.Infrastrucre.Migrations
{
    /// <inheritdoc />
    public partial class update_knowlege_document : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "external_document_id",
                schema: "knowledge",
                table: "documents",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Content",
                schema: "knowledge",
                table: "documents",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Content",
                schema: "knowledge",
                table: "documents");

            migrationBuilder.AlterColumn<int>(
                name: "external_document_id",
                schema: "knowledge",
                table: "documents",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);
        }
    }
}
