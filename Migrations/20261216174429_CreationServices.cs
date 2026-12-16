using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace e_JIRAMA.Migrations
{
    /// <inheritdoc />
    public partial class CreationServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Coupures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Type = table.Column<string>(type: "text", nullable: false),
                    Annonce = table.Column<string>(type: "text", nullable: false),
                    Motif = table.Column<string>(type: "text", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Quartier = table.Column<string>(type: "text", nullable: false),
                    Endroit = table.Column<string>(type: "text", nullable: false),
                    Etat = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coupures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Equipes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nom = table.Column<string>(type: "text", nullable: false),
                    Disponible = table.Column<bool>(type: "boolean", nullable: false),
                    Lieu = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    HeureDebut = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    HeureFin = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    Cause = table.Column<string>(type: "text", nullable: false),
                    Lieu = table.Column<string>(type: "text", nullable: false),
                    Equipe = table.Column<string>(type: "text", nullable: false),
                    Statut = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Coupures",
                columns: new[] { "Id", "Annonce", "Date", "Endroit", "Etat", "Motif", "Quartier", "Type" },
                values: new object[,]
                {
                    { 1, "Coupure d'électricité", new DateOnly(2026, 12, 14), "BELANITRA - AMBOHIBARY - ANOSIARIVO - AMBOHIMANGA - AMBOANJOBE - AMBODIFAHITRA - AMBOHIDRABIBY - AMBATOMANJAKA - AMPAHIDRALAMBO - TALATAVOLONONDRY - AVARATSENA - AMBOLO - ANKOROMBE - AMBOHITROLOMAHITSY - AMBOHIMANARIVO - AMBOHIBAO - AMBATOVINKINA - ANDRAIAMPAMAKY - ANTSAHALALINA - ATSIMOTSENA - IFALIMANJAKA - AMBOHITSOA - MANGARIVOTRA - AMBODIVONDROA - AMBOHIBARY - AMBATOMENA - AMBOHITSEHENO - ANKAFOTRA - AMBOHITRAKATSO - AMBIATIBE - AMBOHITSARATANY - ANKAZONDANDY - AMBOHIMARINA - AMBATOLAMPITSIMAHAFOTSY - ASECNA - AMBOHIDAVA - MERIMANDROSO - ALATSINAINY - ANKOSY - AMBATOARANANA - ANJOMAKELY - FIAKARANA - CROC FARME - AMBATOMENA - AMBOHITSIMELOKA - ANJAKAHIDRO - ANJAZAFOHY - AMBOHITSIROA - AMBATOLAONA - AMBATOMENA - ALAKAMISY ANOSIALA - MANDROSOA - AMBOHIPIARA - GOLF - ANDAKANA - LFL - IMERINAVARATRA - TSIMAHANDRY ANKATSAKA - ANTANANTANANA - MANJAKAZAFY - AMPASONOMBY - MAHITSY - ANDRANOVAKY - SERICULTURE - BEVOMANGA - AMBOHIMILEMAKA - AMPANOTOKANA - ANTSEVABE - ANDRANOVELONA - MONASTERA - ANTANETIBE - MAHAZAZA", "Intervention en cours", "Non précisé", "TNNO", "Électricité" },
                    { 2, "Coupure d'électricité", new DateOnly(2026, 12, 14), "MANDROSEZA - AMBOHIDRASERIKA - FENOMANANA - AMPAMANTANANA - ANDRONDRA - IVANJA - AMBOHITSOA - ENDUMA - SAROPODY - AMBOHIMANATRIKA - LE COFRUIT - STAR - AMBODIVOANJO - ANKARAOBATO - IFARIHY - HABIBO - TANJOMBATO AMBANIATSIMO - ANKADILALAMPOTSY - MALAZA - VOLOTARA - AMBOHIMANALA - MAHALAVOLONA - BEVALALA - MALAHO - SOAVINA - BELAMBANANA - ANDOHARANOFOTSY - MANDROMENA - IAVOLOHA - ANDRAHARO - ZONE GALAXI - ANOSIVAVAKA - AMBODIVONIKELY - AMBOHIMANARINA - AMBODIMITA - AMPADRIAMBEHIVAVY - AMBASSADE USA - BPPAR - AMBARAVARANKAZO - AMBOHIDROA - AMBATOLAMPY - MAMAMBA - AMBOAROHY - AMBOHIBAO - BIANCO - ANTANETIBE - PAON D'OR - MAIBAHOAKA - FITROAFANA - ANDRANOTAPAHINA - MANDRIAMBERO - AMBOHIDRATRIMO - ALAKAMISY VITOGAZ ANJANAMASINA - FANAVOTANA", "Intervention en cours", "Non précisé", "ZIFms - ANDRAHARO", "Électricité" },
                    { 3, "Coupure d'électricité", new DateOnly(2026, 12, 14), "AMBODIVONA - TSARAMASAY ANKORONDRANO - ANDRANOMAHERY - ALAROBIA - MORARANO", "Intervention en cours", "Non précisé", "N°26", "Électricité" },
                    { 4, "Coupure d'électricité", new DateOnly(2026, 12, 15), "ANOSIZATO - AMBODIVONA - VAHILAVA - AMPAHITROSY - ANTANETIKELY - ANTANIMENAKELY - ANTANDROKOMBAY - AMBOHIMAMORY - AMPITATAFIKA - FALIARIVO - AMBOHIMIADANA - ALATSINAINIAMBAZAHA - ANJANAMANORO - AMBODIAFONTSY - MALAZA - FENOARIVO - SANATORIUM - AMBOHIJAFY - BENASANDRATRA - RNM - AMBOHIMASINA - VONTOVORONA - CNAPS - MAIZINANDRO - AMBOHIDRAZANA - TSARAHONENANA - ALAKAMISY - PROGRANIT - AMBATOMIRAHAVAVY - ADONIS - TSARATANANA - IMERINTSIATOSIKA - RAAL - MANGATANY - ARIVONIMAMO - AMBOHITRAMBO - AMBODIFARIHY - ANTABOAKA - ZOMABEALOKA - SOAMAHAMANINA - MIARINARIVO - ANALAVORY - AMPEFY - SOAVINANDRIANA - MANANASY", "Intervention en cours", "Non précisé", "ARIVO", "Électricité" },
                    { 5, "Coupure d'électricité", new DateOnly(2026, 12, 15), "JOVENA ANDOHATAPENAKA - CDA - ROUTE DIGUE - AKOOR DIGUE - VILLAGE VOARA - AMBODIHADY - MAROBIBY - AMBOHIDRAPETO - AMBOHIMIDASY - ANKADIMANGA - BEHENJY - ANTOETRA - AMBODIFASIKA - ANDOHATANJONA - ANOSIKELY - AMBOHITRIMANJAKA - ANOSIMANJAKA - AMPANGABE - TANJONDAVA - ANDRANORO - ANDRANOMENA - CITÉ DES ASSUREURS - MACOTEX - BEL AIR - FARALAZA - AMBOROMPOTSY - IMERINAFOVOANY - TALATAMATY", "Intervention en cours", "Non précisé", "ZIO", "Électricité" },
                    { 6, "Coupure d'électricité", new DateOnly(2026, 12, 15), "ANDRAHARO - ZONE GALAXI - ANOSIVAVAKA - AMBODIVONIKELY - AMBOHIMANARINA - AMBODIMITA - AMPADRIAMBEHIVAVY - AMBASSADE USA - BPPAR - AMBARAVARANKAZO - AMBOHIDROA - AMBATOLAMPY - MAMAMBA - AMBOAROHY - AMBOHIBAO - BIANCO - ANTANETIBE - PAON D'OR - MAIBAHOAKA - FITROAFANA - ANDRANOTAPAHINA - MANDRIAMBERO - AMBOHIDRATRIMO - ALAKAMISY VITOGAZ ANJANAMASINA - FANAVOTANA", "Intervention en cours", "Non précisé", "ANDRAHARO", "Électricité" },
                    { 7, "Coupure d'électricité", new DateOnly(2026, 12, 15), "FASANKARANA - ANOSIMAHAVELONA - ANKADIMBAHOAKA - SOANIERANA - NAMONTANA - MANANJARA - FILATEX - ANDRONDRA - ANKADITOHO - MORARANO - MANAKAMBAHINY - MIANDRARIVO - AMBATOROKA - AMBOHIPO - ANDOHAN'I MANDROSEZA - CITÉ AMBOHIPO - AMBOLOKANDRINA - AMPAHATEZA - ANDRAVITOTO - BIBILAVA - MANDROSEZA - AMBOHIDRASERIKA - FENOMANANA - AMPAMANTANANA - ANDRONDRA - IVANJA - AMBOHITSOA - ENDUMA - SAROPODY - AMBOHIMANATRIKA - LE COFRUIT - STAR - AMBODIVOANJO - ANKARAOBATO - IFARIHY - HABIBO - TANJOMBATO - AMBANIATSIMO - ANKADILALAMPOTSY - MALAZA - VOLOTARA - AMBOHIMANALA - MAHALAVOLONA - BEVALALA - MALAHO - SOAVINA - BELAMBANANA - ANDOHARANOFOTSY - MANDROMENA - IAVOLOHA", "Intervention en cours", "Non précisé", "D1 sy ZiFms", "Électricité" },
                    { 8, "Coupure d'électricité", new DateOnly(2026, 12, 16), "AMBOHIMANAMBOLA - IMERINKASININA - AMBOHIDRAZANA - ANJEVA - ANDRANONOMBY - AMBOHIDRAY - AMBOHIMALAZA - AMBOHITROMBY - AMBOHIMANGAKELY - AMBOHIMARINA - NANDIHIZANA - AMBATOLAMPIKELY - AMBANITSENA - AMBOHIBEHASINA - FANDRAKOTRA - MANAKAVALY - ANJEPY - ENJEP - CARION - ANGAVOKELY - SABOTSIKELY - AMBOHIMIFANGITRA - IRAVOANDRIANA - ALAROBIA - ANTSAHAMAINA - AMBATOMANGA - ANTAMENAKA - ANKORONA - AMBOHITROMBALAHY - AMBOHIMIFONA - AMBOHITSOABE - AMBOHITRANDRIAMANITRA - SAMBAINA - AMBATOMAFANA - AMBOHIBARY - GENIE MILITAIRE - AMBOHIMANDRY - MANJAKANDRIANA - SAMIA - MAROSAHONA - AMBATOLAONA - ANKERAMADINIKA - AMPASIMPOTSY - MAHITSITADY - MANTASOA ZONE VI - L'HERMITAGE - LE CHALET - CORPS DE LA PAIX - MANTASOA ZONE 1,2ET3 - MASOMBAHINY - BELANITRA - AMBOHIBARY - ANOSIARIVO - AMBOHIMANGA - AMBOANJOBE - AMBODIFAHITRA - AMBOHIDRABIBY - AMBATOMANJAKA - AMPAHIDRALAMBO - TALATAVOLONONDRY - AVARATSENA - AMBOLO - ANKOROMBE - AMBOHITROLOMAHITSY - AMBOHIMANARIVO - AMBOHIBAO - AMBATOVINKINA - ANDRAIAMPAMAKY - ANTSAHALALINA - ATSIMOTSENA - IFALIMANJAKA - AMBOHITSOA - MANGARIVOTRA - AMBODIVONDROA - AMBOHIBARY - AMBATOMENA - AMBOHITSEHENO - ANKAFOTRA - AMBOHITRAKATSO - AMBIATIBE - AMBOHITSARATANY - ANKAZONDANDY - AMBOHIMARINA - AMBATOLAMPITSIMAHAFOTSY - ASECNA - AMBOHIDAVA - MERIMANDROSO - ALATSINAINY - ANKOSY - AMBATOARANANA - ANJOMAKELY - FIAKARANA - CROC FARME - AMBATOMENA - AMBOHITSIMELOKA - ANJAKAHIDRO - ANJAZAFOHY - AMBOHITSIROA - AMBATOLAONA - AMBATOMENA - ALAKAMISY - ANOSIALA - MANDROSOA - AMBOHIPIARA", "Intervention en cours", "Non précisé", "EST sy TNNO", "Électricité" },
                    { 9, "Perturbation d'eau", new DateOnly(2026, 12, 16), "Andraharo - Anosivavaka - Ambohimiadana - Ambohimanarina - Ambodihady - Ambohibao - Andranoro - Amboavahy - Andranomena - Ambohidroa - Imerinafovoany - Talatamaty - Mandrosoa Ivato - Ambohijanahary - Ankadindravola - Ambodimita - Andranomena", "Intervention en cours", "Défaillance du boîtier de commande", "Non précisé", "Eau" },
                    { 10, "Coupure d'eau", new DateOnly(2026, 12, 12), "Ambohimahitsy - Ankotsirano - Ikianja - Ankadindambo - Ambohimangakely - Ambatomaro - Antsobolo - Akandrina - Ampatsy - Soamanandrariny", "Intervention en cours", "Rupture de canalisation", "Non précisé", "Eau" },
                    { 11, "Coupure d'eau", new DateOnly(2026, 12, 13), "Merimandroso - Vonelina - Antsahakely - Marobiby - Ambohidrapeto - Antanetibe - Andramahavola - Avaratsena", "Intervention en cours", "Maintenance des infrastructures", "Non précisé", "Eau" }
                });

            migrationBuilder.InsertData(
                table: "Equipes",
                columns: new[] { "Id", "Disponible", "Lieu", "Nom" },
                values: new object[,]
                {
                    { 1, false, "TSARAHASINA - BETSIZARAINA", "Équipe Élagage 1" },
                    { 2, false, "MALAZA - VOLOTARA - BEVALALA - AMBOHIMANALA - MAHALAVOLONA", "Équipe Élagage 2" },
                    { 3, false, "SOAVINIMERINA - AMBOHITRANTENAINA - AMBOHITRANDRIAMANJAKA", "Équipe Poteaux 1" },
                    { 4, false, "AMBOHITRINIMANGA - ANOSY AVARATRA", "Équipe Réseau 1" },
                    { 5, false, "AMBOHIMARINA - ANTANAMBAO AMBOHIMANGA ROVA", "Équipe Poteaux 2" },
                    { 6, false, "AMBODIVONA - ANKORONDRANO - ANDRANOMAHERY - ALAROBIA - MORARANO - IVANDRY", "Équipe Maintenance 1" },
                    { 7, false, "SOCIÉTÉ SODEAM ANKORONDRANO", "Équipe Élagage 3" },
                    { 8, false, "SOAVIMASOANDRO - IVATO", "Équipe Poteaux 3" },
                    { 9, false, "ANKANDRINA - SOAMANANDRARINY - AMBATOMARO - AMBOHIDAHY - ANKADINDRAMAMY - MAHAZO", "Équipe Élagage 4" },
                    { 10, false, "ANTANETIKELY - AMBOHIJOKY - ANTABOAKA - ANTAKIKY", "Équipe Réseau 2" },
                    { 11, false, "AMBATOLAMPY - ANTEHIROKA", "Équipe Maintenance 2" },
                    { 12, false, "AMPANARIVONY", "Équipe Élagage 5" },
                    { 13, false, "AMBOHITSOA - IVANJA", "Équipe Maintenance 3" },
                    { 14, false, "ANTANETIKELY - AMBOHIJOKY - ANTABOAKA - ANTAKIKY", "Équipe Réseau 3" },
                    { 15, false, "MANDROMENA - MAHABO - ANDOHARANOFOTSY", "Équipe Maintenance 4" },
                    { 16, false, "ANDRALANITRA - ANTSOBOLO", "Équipe Élagage 6" },
                    { 17, true, null, "Équipe Eau 1" },
                    { 18, true, null, "Équipe Eau 2" },
                    { 19, true, null, "Équipe Secours 1" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Cause", "Date", "Equipe", "HeureDebut", "HeureFin", "Lieu", "Statut" },
                values: new object[,]
                {
                    { 1, "Élagage des arbres", new DateOnly(2026, 12, 11), "Équipe Élagage 1", new TimeOnly(11, 0, 0), new TimeOnly(15, 0, 0), "TSARAHASINA - BETSIZARAINA", "Programmé" },
                    { 2, "Élagage des arbres", new DateOnly(2026, 12, 12), "Équipe Élagage 2", new TimeOnly(9, 0, 0), new TimeOnly(14, 0, 0), "MALAZA - VOLOTARA - BEVALALA - AMBOHIMANALA - MAHALAVOLONA", "Programmé" },
                    { 3, "Déplacement des poteaux électriques", new DateOnly(2026, 12, 12), "Équipe Poteaux 1", new TimeOnly(11, 0, 0), new TimeOnly(14, 0, 0), "SOAVINIMERINA - AMBOHITRANTENAINA - AMBOHITRANDRIAMANJAKA", "Programmé" },
                    { 4, "Renforcement de la puissance électrique", new DateOnly(2026, 12, 12), "Équipe Réseau 1", new TimeOnly(11, 0, 0), new TimeOnly(15, 0, 0), "AMBOHITRINIMANGA - ANOSY AVARATRA", "Programmé" },
                    { 5, "Remplacement des poteaux électriques et élagage des arbres", new DateOnly(2026, 12, 12), "Équipe Poteaux 2", new TimeOnly(11, 0, 0), new TimeOnly(15, 0, 0), "AMBOHIMARINA - ANTANAMBAO AMBOHIMANGA ROVA", "Programmé" },
                    { 6, "Maintenance des infrastructures à la sous-station AMBODIVONA", new DateOnly(2026, 12, 13), "Équipe Maintenance 1", new TimeOnly(8, 0, 0), new TimeOnly(12, 0, 0), "AMBODIVONA - ANKORONDRANO - ANDRANOMAHERY - ALAROBIA - MORARANO - IVANDRY", "Programmé" },
                    { 7, "Élagage des arbres", new DateOnly(2026, 12, 13), "Équipe Élagage 3", new TimeOnly(10, 0, 0), new TimeOnly(12, 0, 0), "SOCIÉTÉ SODEAM ANKORONDRANO", "Programmé" },
                    { 8, "Remplacement des poteaux électriques en bois par des poteaux en béton et élagage des arbres", new DateOnly(2026, 12, 13), "Équipe Poteaux 3", new TimeOnly(10, 0, 0), new TimeOnly(17, 0, 0), "SOAVIMASOANDRO - IVATO", "Programmé" },
                    { 9, "Élagage des arbres", new DateOnly(2026, 12, 13), "Équipe Élagage 4", new TimeOnly(11, 0, 0), new TimeOnly(15, 0, 0), "ANKANDRINA - SOAMANANDRARINY - AMBATOMARO - AMBOHIDAHY - ANKADINDRAMAMY - MAHAZO", "Programmé" },
                    { 10, "Pose DMT CC - armements et poulies", new DateOnly(2026, 12, 15), "Équipe Réseau 2", new TimeOnly(10, 0, 0), new TimeOnly(17, 0, 0), "ANTANETIKELY - AMBOHIJOKY - ANTABOAKA - ANTAKIKY", "Programmé" },
                    { 11, "Maintenance des infrastructures et remplacement du disjoncteur", new DateOnly(2026, 12, 15), "Équipe Maintenance 2", new TimeOnly(11, 0, 0), new TimeOnly(15, 0, 0), "AMBATOLAMPY - ANTEHIROKA", "Programmé" },
                    { 12, "Élagage des arbres", new DateOnly(2026, 12, 15), "Équipe Élagage 5", new TimeOnly(12, 0, 0), new TimeOnly(13, 30, 0), "AMPANARIVONY", "Programmé" },
                    { 13, "Maintenance des infrastructures et remplacement des cosses", new DateOnly(2026, 12, 16), "Équipe Maintenance 3", new TimeOnly(10, 0, 0), new TimeOnly(14, 0, 0), "AMBOHITSOA - IVANJA", "Programmé" },
                    { 14, "Pose DMT CC - armements et poulies", new DateOnly(2026, 12, 17), "Équipe Réseau 3", new TimeOnly(10, 0, 0), new TimeOnly(17, 0, 0), "ANTANETIKELY - AMBOHIJOKY - ANTABOAKA - ANTAKIKY", "Programmé" },
                    { 15, "Maintenance des infrastructures et remplacement du disjoncteur", new DateOnly(2026, 12, 17), "Équipe Maintenance 4", new TimeOnly(11, 0, 0), new TimeOnly(15, 0, 0), "MANDROMENA - MAHABO - ANDOHARANOFOTSY", "Programmé" },
                    { 16, "Élagage des arbres et remplacement des câbles électriques à ANTSOBOLO", new DateOnly(2026, 12, 17), "Équipe Élagage 6", new TimeOnly(11, 0, 0), new TimeOnly(15, 0, 0), "ANDRALANITRA - ANTSOBOLO", "Programmé" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Coupures");

            migrationBuilder.DropTable(
                name: "Equipes");

            migrationBuilder.DropTable(
                name: "Services");
        }
    }
}
