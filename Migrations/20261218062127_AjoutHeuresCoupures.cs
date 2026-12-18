using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace e_JIRAMA.Migrations
{
    /// <inheritdoc />
    public partial class AjoutHeuresCoupures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeOnly>(
                name: "HeureDebut",
                table: "Coupures",
                type: "time without time zone",
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "HeureFin",
                table: "Coupures",
                type: "time without time zone",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Coupures",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "HeureDebut", "HeureFin" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Coupures",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "HeureDebut", "HeureFin" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Coupures",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "HeureDebut", "HeureFin" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Coupures",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "HeureDebut", "HeureFin" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Coupures",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "HeureDebut", "HeureFin" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Coupures",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "HeureDebut", "HeureFin" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Coupures",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "HeureDebut", "HeureFin" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Coupures",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "HeureDebut", "HeureFin" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Coupures",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "HeureDebut", "HeureFin" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Coupures",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "HeureDebut", "HeureFin" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Coupures",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "HeureDebut", "HeureFin" },
                values: new object[] { null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HeureDebut",
                table: "Coupures");

            migrationBuilder.DropColumn(
                name: "HeureFin",
                table: "Coupures");
        }
    }
}
