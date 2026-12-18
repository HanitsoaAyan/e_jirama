using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace e_JIRAMA.Migrations
{
    /// <inheritdoc />
    public partial class AjoutAvertissements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AvertissementDate",
                table: "AspNetUsers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AvertissementLimite",
                table: "AspNetUsers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AvertissementMotif",
                table: "AspNetUsers",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvertissementDate",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "AvertissementLimite",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "AvertissementMotif",
                table: "AspNetUsers");
        }
    }
}
