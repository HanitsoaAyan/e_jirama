using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace e_JIRAMA.Migrations
{
    /// <inheritdoc />
    public partial class SuppressionFactures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "SupprimeeClient",
                table: "Factures",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SupprimeeJirama",
                table: "Factures",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SupprimeeClient",
                table: "Factures");

            migrationBuilder.DropColumn(
                name: "SupprimeeJirama",
                table: "Factures");
        }
    }
}
