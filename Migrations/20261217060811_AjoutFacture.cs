using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace e_JIRAMA.Migrations
{
    /// <inheritdoc />
    public partial class AjoutFacture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Factures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Numero = table.Column<string>(type: "text", nullable: false),
                    Mois = table.Column<int>(type: "integer", nullable: false),
                    Annee = table.Column<int>(type: "integer", nullable: false),
                    DateEdition = table.Column<DateOnly>(type: "date", nullable: false),
                    DateLimitePaiement = table.Column<DateOnly>(type: "date", nullable: false),
                    ElectriciteAncienIndex = table.Column<decimal>(type: "numeric", nullable: false),
                    ElectriciteNouvelIndex = table.Column<decimal>(type: "numeric", nullable: false),
                    ElectriciteConsommation = table.Column<decimal>(type: "numeric", nullable: false),
                    ElectricitePrixUnitaire = table.Column<decimal>(type: "numeric", nullable: false),
                    ElectriciteMontant = table.Column<decimal>(type: "numeric", nullable: false),
                    EauAncienIndex = table.Column<decimal>(type: "numeric", nullable: false),
                    EauNouvelIndex = table.Column<decimal>(type: "numeric", nullable: false),
                    EauConsommation = table.Column<decimal>(type: "numeric", nullable: false),
                    EauPrixUnitaire = table.Column<decimal>(type: "numeric", nullable: false),
                    EauMontant = table.Column<decimal>(type: "numeric", nullable: false),
                    Redevance = table.Column<decimal>(type: "numeric", nullable: false),
                    Taxes = table.Column<decimal>(type: "numeric", nullable: false),
                    Total = table.Column<decimal>(type: "numeric", nullable: false),
                    DejaPaye = table.Column<decimal>(type: "numeric", nullable: false),
                    NetAPayer = table.Column<decimal>(type: "numeric", nullable: false),
                    Statut = table.Column<string>(type: "text", nullable: false),
                    MoyenPaiement = table.Column<string>(type: "text", nullable: true),
                    DatePaiement = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UtilisateurId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Factures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Factures_AspNetUsers_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Factures_UtilisateurId",
                table: "Factures",
                column: "UtilisateurId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Factures");
        }
    }
}
