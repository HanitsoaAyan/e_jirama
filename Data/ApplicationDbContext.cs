using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using e_JIRAMA.Models;

namespace e_JIRAMA.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Coupure> Coupures => Set<Coupure>();
    public DbSet<ServiceJirama> Services => Set<ServiceJirama>();
    public DbSet<Equipe> Equipes => Set<Equipe>();
    public DbSet<Plainte> Plaintes => Set<Plainte>();
    public DbSet<Signalement> Signalements => Set<Signalement>();
    public DbSet<Facture> Factures => Set<Facture>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Coupure>().HasData(
            new Coupure
            {
                Id = 1,
                Type = "Électricité",
                Annonce = "Coupure d'électricité",
                Motif = "Non précisé",
                Date = new DateOnly(2026, 12, 14),
                Quartier = "TNNO",
                Endroit = "BELANITRA - AMBOHIBARY - ANOSIARIVO - AMBOHIMANGA - AMBOANJOBE - AMBODIFAHITRA - AMBOHIDRABIBY - AMBATOMANJAKA - AMPAHIDRALAMBO - TALATAVOLONONDRY - AVARATSENA - AMBOLO - ANKOROMBE - AMBOHITROLOMAHITSY - AMBOHIMANARIVO - AMBOHIBAO - AMBATOVINKINA - ANDRAIAMPAMAKY - ANTSAHALALINA - ATSIMOTSENA - IFALIMANJAKA - AMBOHITSOA - MANGARIVOTRA - AMBODIVONDROA - AMBOHIBARY - AMBATOMENA - AMBOHITSEHENO - ANKAFOTRA - AMBOHITRAKATSO - AMBIATIBE - AMBOHITSARATANY - ANKAZONDANDY - AMBOHIMARINA - AMBATOLAMPITSIMAHAFOTSY - ASECNA - AMBOHIDAVA - MERIMANDROSO - ALATSINAINY - ANKOSY - AMBATOARANANA - ANJOMAKELY - FIAKARANA - CROC FARME - AMBATOMENA - AMBOHITSIMELOKA - ANJAKAHIDRO - ANJAZAFOHY - AMBOHITSIROA - AMBATOLAONA - AMBATOMENA - ALAKAMISY ANOSIALA - MANDROSOA - AMBOHIPIARA - GOLF - ANDAKANA - LFL - IMERINAVARATRA - TSIMAHANDRY ANKATSAKA - ANTANANTANANA - MANJAKAZAFY - AMPASONOMBY - MAHITSY - ANDRANOVAKY - SERICULTURE - BEVOMANGA - AMBOHIMILEMAKA - AMPANOTOKANA - ANTSEVABE - ANDRANOVELONA - MONASTERA - ANTANETIBE - MAHAZAZA",
                Etat = "Intervention en cours"
            },
            new Coupure
            {
                Id = 2,
                Type = "Électricité",
                Annonce = "Coupure d'électricité",
                Motif = "Non précisé",
                Date = new DateOnly(2026, 12, 14),
                Quartier = "ZIFms - ANDRAHARO",
                Endroit = "MANDROSEZA - AMBOHIDRASERIKA - FENOMANANA - AMPAMANTANANA - ANDRONDRA - IVANJA - AMBOHITSOA - ENDUMA - SAROPODY - AMBOHIMANATRIKA - LE COFRUIT - STAR - AMBODIVOANJO - ANKARAOBATO - IFARIHY - HABIBO - TANJOMBATO AMBANIATSIMO - ANKADILALAMPOTSY - MALAZA - VOLOTARA - AMBOHIMANALA - MAHALAVOLONA - BEVALALA - MALAHO - SOAVINA - BELAMBANANA - ANDOHARANOFOTSY - MANDROMENA - IAVOLOHA - ANDRAHARO - ZONE GALAXI - ANOSIVAVAKA - AMBODIVONIKELY - AMBOHIMANARINA - AMBODIMITA - AMPADRIAMBEHIVAVY - AMBASSADE USA - BPPAR - AMBARAVARANKAZO - AMBOHIDROA - AMBATOLAMPY - MAMAMBA - AMBOAROHY - AMBOHIBAO - BIANCO - ANTANETIBE - PAON D'OR - MAIBAHOAKA - FITROAFANA - ANDRANOTAPAHINA - MANDRIAMBERO - AMBOHIDRATRIMO - ALAKAMISY VITOGAZ ANJANAMASINA - FANAVOTANA",
                Etat = "Intervention en cours"
            },
            new Coupure
            {
                Id = 3,
                Type = "Électricité",
                Annonce = "Coupure d'électricité",
                Motif = "Non précisé",
                Date = new DateOnly(2026, 12, 14),
                Quartier = "N°26",
                Endroit = "AMBODIVONA - TSARAMASAY ANKORONDRANO - ANDRANOMAHERY - ALAROBIA - MORARANO",
                Etat = "Intervention en cours"
            },
            new Coupure
            {
                Id = 4,
                Type = "Électricité",
                Annonce = "Coupure d'électricité",
                Motif = "Non précisé",
                Date = new DateOnly(2026, 12, 15),
                Quartier = "ARIVO",
                Endroit = "ANOSIZATO - AMBODIVONA - VAHILAVA - AMPAHITROSY - ANTANETIKELY - ANTANIMENAKELY - ANTANDROKOMBAY - AMBOHIMAMORY - AMPITATAFIKA - FALIARIVO - AMBOHIMIADANA - ALATSINAINIAMBAZAHA - ANJANAMANORO - AMBODIAFONTSY - MALAZA - FENOARIVO - SANATORIUM - AMBOHIJAFY - BENASANDRATRA - RNM - AMBOHIMASINA - VONTOVORONA - CNAPS - MAIZINANDRO - AMBOHIDRAZANA - TSARAHONENANA - ALAKAMISY - PROGRANIT - AMBATOMIRAHAVAVY - ADONIS - TSARATANANA - IMERINTSIATOSIKA - RAAL - MANGATANY - ARIVONIMAMO - AMBOHITRAMBO - AMBODIFARIHY - ANTABOAKA - ZOMABEALOKA - SOAMAHAMANINA - MIARINARIVO - ANALAVORY - AMPEFY - SOAVINANDRIANA - MANANASY",
                Etat = "Intervention en cours"
            },
            new Coupure
            {
                Id = 5,
                Type = "Électricité",
                Annonce = "Coupure d'électricité",
                Motif = "Non précisé",
                Date = new DateOnly(2026, 12, 15),
                Quartier = "ZIO",
                Endroit = "JOVENA ANDOHATAPENAKA - CDA - ROUTE DIGUE - AKOOR DIGUE - VILLAGE VOARA - AMBODIHADY - MAROBIBY - AMBOHIDRAPETO - AMBOHIMIDASY - ANKADIMANGA - BEHENJY - ANTOETRA - AMBODIFASIKA - ANDOHATANJONA - ANOSIKELY - AMBOHITRIMANJAKA - ANOSIMANJAKA - AMPANGABE - TANJONDAVA - ANDRANORO - ANDRANOMENA - CITÉ DES ASSUREURS - MACOTEX - BEL AIR - FARALAZA - AMBOROMPOTSY - IMERINAFOVOANY - TALATAMATY",
                Etat = "Intervention en cours"
            },
            new Coupure
            {
                Id = 6,
                Type = "Électricité",
                Annonce = "Coupure d'électricité",
                Motif = "Non précisé",
                Date = new DateOnly(2026, 12, 15),
                Quartier = "ANDRAHARO",
                Endroit = "ANDRAHARO - ZONE GALAXI - ANOSIVAVAKA - AMBODIVONIKELY - AMBOHIMANARINA - AMBODIMITA - AMPADRIAMBEHIVAVY - AMBASSADE USA - BPPAR - AMBARAVARANKAZO - AMBOHIDROA - AMBATOLAMPY - MAMAMBA - AMBOAROHY - AMBOHIBAO - BIANCO - ANTANETIBE - PAON D'OR - MAIBAHOAKA - FITROAFANA - ANDRANOTAPAHINA - MANDRIAMBERO - AMBOHIDRATRIMO - ALAKAMISY VITOGAZ ANJANAMASINA - FANAVOTANA",
                Etat = "Intervention en cours"
            },
            new Coupure
            {
                Id = 7,
                Type = "Électricité",
                Annonce = "Coupure d'électricité",
                Motif = "Non précisé",
                Date = new DateOnly(2026, 12, 15),
                Quartier = "D1 sy ZiFms",
                Endroit = "FASANKARANA - ANOSIMAHAVELONA - ANKADIMBAHOAKA - SOANIERANA - NAMONTANA - MANANJARA - FILATEX - ANDRONDRA - ANKADITOHO - MORARANO - MANAKAMBAHINY - MIANDRARIVO - AMBATOROKA - AMBOHIPO - ANDOHAN'I MANDROSEZA - CITÉ AMBOHIPO - AMBOLOKANDRINA - AMPAHATEZA - ANDRAVITOTO - BIBILAVA - MANDROSEZA - AMBOHIDRASERIKA - FENOMANANA - AMPAMANTANANA - ANDRONDRA - IVANJA - AMBOHITSOA - ENDUMA - SAROPODY - AMBOHIMANATRIKA - LE COFRUIT - STAR - AMBODIVOANJO - ANKARAOBATO - IFARIHY - HABIBO - TANJOMBATO - AMBANIATSIMO - ANKADILALAMPOTSY - MALAZA - VOLOTARA - AMBOHIMANALA - MAHALAVOLONA - BEVALALA - MALAHO - SOAVINA - BELAMBANANA - ANDOHARANOFOTSY - MANDROMENA - IAVOLOHA",
                Etat = "Intervention en cours"
            },
            new Coupure
            {
                Id = 8,
                Type = "Électricité",
                Annonce = "Coupure d'électricité",
                Motif = "Non précisé",
                Date = new DateOnly(2026, 12, 16),
                Quartier = "EST sy TNNO",
                Endroit = "AMBOHIMANAMBOLA - IMERINKASININA - AMBOHIDRAZANA - ANJEVA - ANDRANONOMBY - AMBOHIDRAY - AMBOHIMALAZA - AMBOHITROMBY - AMBOHIMANGAKELY - AMBOHIMARINA - NANDIHIZANA - AMBATOLAMPIKELY - AMBANITSENA - AMBOHIBEHASINA - FANDRAKOTRA - MANAKAVALY - ANJEPY - ENJEP - CARION - ANGAVOKELY - SABOTSIKELY - AMBOHIMIFANGITRA - IRAVOANDRIANA - ALAROBIA - ANTSAHAMAINA - AMBATOMANGA - ANTAMENAKA - ANKORONA - AMBOHITROMBALAHY - AMBOHIMIFONA - AMBOHITSOABE - AMBOHITRANDRIAMANITRA - SAMBAINA - AMBATOMAFANA - AMBOHIBARY - GENIE MILITAIRE - AMBOHIMANDRY - MANJAKANDRIANA - SAMIA - MAROSAHONA - AMBATOLAONA - ANKERAMADINIKA - AMPASIMPOTSY - MAHITSITADY - MANTASOA ZONE VI - L'HERMITAGE - LE CHALET - CORPS DE LA PAIX - MANTASOA ZONE 1,2ET3 - MASOMBAHINY - BELANITRA - AMBOHIBARY - ANOSIARIVO - AMBOHIMANGA - AMBOANJOBE - AMBODIFAHITRA - AMBOHIDRABIBY - AMBATOMANJAKA - AMPAHIDRALAMBO - TALATAVOLONONDRY - AVARATSENA - AMBOLO - ANKOROMBE - AMBOHITROLOMAHITSY - AMBOHIMANARIVO - AMBOHIBAO - AMBATOVINKINA - ANDRAIAMPAMAKY - ANTSAHALALINA - ATSIMOTSENA - IFALIMANJAKA - AMBOHITSOA - MANGARIVOTRA - AMBODIVONDROA - AMBOHIBARY - AMBATOMENA - AMBOHITSEHENO - ANKAFOTRA - AMBOHITRAKATSO - AMBIATIBE - AMBOHITSARATANY - ANKAZONDANDY - AMBOHIMARINA - AMBATOLAMPITSIMAHAFOTSY - ASECNA - AMBOHIDAVA - MERIMANDROSO - ALATSINAINY - ANKOSY - AMBATOARANANA - ANJOMAKELY - FIAKARANA - CROC FARME - AMBATOMENA - AMBOHITSIMELOKA - ANJAKAHIDRO - ANJAZAFOHY - AMBOHITSIROA - AMBATOLAONA - AMBATOMENA - ALAKAMISY - ANOSIALA - MANDROSOA - AMBOHIPIARA",
                Etat = "Intervention en cours"
            },
            new Coupure
            {
                Id = 9,
                Type = "Eau",
                Annonce = "Perturbation d'eau",
                Motif = "Défaillance du boîtier de commande",
                Date = new DateOnly(2026, 12, 16),
                Quartier = "Non précisé",
                Endroit = "Andraharo - Anosivavaka - Ambohimiadana - Ambohimanarina - Ambodihady - Ambohibao - Andranoro - Amboavahy - Andranomena - Ambohidroa - Imerinafovoany - Talatamaty - Mandrosoa Ivato - Ambohijanahary - Ankadindravola - Ambodimita - Andranomena",
                Etat = "Intervention en cours"
            },
            new Coupure
            {
                Id = 10,
                Type = "Eau",
                Annonce = "Coupure d'eau",
                Motif = "Rupture de canalisation",
                Date = new DateOnly(2026, 12, 12),
                Quartier = "Non précisé",
                Endroit = "Ambohimahitsy - Ankotsirano - Ikianja - Ankadindambo - Ambohimangakely - Ambatomaro - Antsobolo - Akandrina - Ampatsy - Soamanandrariny",
                Etat = "Intervention en cours"
            },
            new Coupure
            {
                Id = 11,
                Type = "Eau",
                Annonce = "Coupure d'eau",
                Motif = "Maintenance des infrastructures",
                Date = new DateOnly(2026, 12, 13),
                Quartier = "Non précisé",
                Endroit = "Merimandroso - Vonelina - Antsahakely - Marobiby - Ambohidrapeto - Antanetibe - Andramahavola - Avaratsena",
                Etat = "Intervention en cours"
            }
        );

        modelBuilder.Entity<ServiceJirama>().HasData(
            new ServiceJirama
            {
                Id = 1,
                Date = new DateOnly(2026, 12, 11),
                HeureDebut = new TimeOnly(11, 0),
                HeureFin = new TimeOnly(15, 0),
                Cause = "Élagage des arbres",
                Lieu = "TSARAHASINA - BETSIZARAINA",
                Equipe = "Équipe Élagage 1",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 2,
                Date = new DateOnly(2026, 12, 12),
                HeureDebut = new TimeOnly(9, 0),
                HeureFin = new TimeOnly(14, 0),
                Cause = "Élagage des arbres",
                Lieu = "MALAZA - VOLOTARA - BEVALALA - AMBOHIMANALA - MAHALAVOLONA",
                Equipe = "Équipe Élagage 2",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 3,
                Date = new DateOnly(2026, 12, 12),
                HeureDebut = new TimeOnly(11, 0),
                HeureFin = new TimeOnly(14, 0),
                Cause = "Déplacement des poteaux électriques",
                Lieu = "SOAVINIMERINA - AMBOHITRANTENAINA - AMBOHITRANDRIAMANJAKA",
                Equipe = "Équipe Poteaux 1",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 4,
                Date = new DateOnly(2026, 12, 12),
                HeureDebut = new TimeOnly(11, 0),
                HeureFin = new TimeOnly(15, 0),
                Cause = "Renforcement de la puissance électrique",
                Lieu = "AMBOHITRINIMANGA - ANOSY AVARATRA",
                Equipe = "Équipe Réseau 1",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 5,
                Date = new DateOnly(2026, 12, 12),
                HeureDebut = new TimeOnly(11, 0),
                HeureFin = new TimeOnly(15, 0),
                Cause = "Remplacement des poteaux électriques et élagage des arbres",
                Lieu = "AMBOHIMARINA - ANTANAMBAO AMBOHIMANGA ROVA",
                Equipe = "Équipe Poteaux 2",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 6,
                Date = new DateOnly(2026, 12, 13),
                HeureDebut = new TimeOnly(8, 0),
                HeureFin = new TimeOnly(12, 0),
                Cause = "Maintenance des infrastructures à la sous-station AMBODIVONA",
                Lieu = "AMBODIVONA - ANKORONDRANO - ANDRANOMAHERY - ALAROBIA - MORARANO - IVANDRY",
                Equipe = "Équipe Maintenance 1",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 7,
                Date = new DateOnly(2026, 12, 13),
                HeureDebut = new TimeOnly(10, 0),
                HeureFin = new TimeOnly(12, 0),
                Cause = "Élagage des arbres",
                Lieu = "SOCIÉTÉ SODEAM ANKORONDRANO",
                Equipe = "Équipe Élagage 3",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 8,
                Date = new DateOnly(2026, 12, 13),
                HeureDebut = new TimeOnly(10, 0),
                HeureFin = new TimeOnly(17, 0),
                Cause = "Remplacement des poteaux électriques en bois par des poteaux en béton et élagage des arbres",
                Lieu = "SOAVIMASOANDRO - IVATO",
                Equipe = "Équipe Poteaux 3",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 9,
                Date = new DateOnly(2026, 12, 13),
                HeureDebut = new TimeOnly(11, 0),
                HeureFin = new TimeOnly(15, 0),
                Cause = "Élagage des arbres",
                Lieu = "ANKANDRINA - SOAMANANDRARINY - AMBATOMARO - AMBOHIDAHY - ANKADINDRAMAMY - MAHAZO",
                Equipe = "Équipe Élagage 4",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 10,
                Date = new DateOnly(2026, 12, 15),
                HeureDebut = new TimeOnly(10, 0),
                HeureFin = new TimeOnly(17, 0),
                Cause = "Pose DMT CC - armements et poulies",
                Lieu = "ANTANETIKELY - AMBOHIJOKY - ANTABOAKA - ANTAKIKY",
                Equipe = "Équipe Réseau 2",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 11,
                Date = new DateOnly(2026, 12, 15),
                HeureDebut = new TimeOnly(11, 0),
                HeureFin = new TimeOnly(15, 0),
                Cause = "Maintenance des infrastructures et remplacement du disjoncteur",
                Lieu = "AMBATOLAMPY - ANTEHIROKA",
                Equipe = "Équipe Maintenance 2",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 12,
                Date = new DateOnly(2026, 12, 15),
                HeureDebut = new TimeOnly(12, 0),
                HeureFin = new TimeOnly(13, 30),
                Cause = "Élagage des arbres",
                Lieu = "AMPANARIVONY",
                Equipe = "Équipe Élagage 5",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 13,
                Date = new DateOnly(2026, 12, 16),
                HeureDebut = new TimeOnly(10, 0),
                HeureFin = new TimeOnly(14, 0),
                Cause = "Maintenance des infrastructures et remplacement des cosses",
                Lieu = "AMBOHITSOA - IVANJA",
                Equipe = "Équipe Maintenance 3",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 14,
                Date = new DateOnly(2026, 12, 17),
                HeureDebut = new TimeOnly(10, 0),
                HeureFin = new TimeOnly(17, 0),
                Cause = "Pose DMT CC - armements et poulies",
                Lieu = "ANTANETIKELY - AMBOHIJOKY - ANTABOAKA - ANTAKIKY",
                Equipe = "Équipe Réseau 3",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 15,
                Date = new DateOnly(2026, 12, 17),
                HeureDebut = new TimeOnly(11, 0),
                HeureFin = new TimeOnly(15, 0),
                Cause = "Maintenance des infrastructures et remplacement du disjoncteur",
                Lieu = "MANDROMENA - MAHABO - ANDOHARANOFOTSY",
                Equipe = "Équipe Maintenance 4",
                Statut = "Programmé"
            },
            new ServiceJirama
            {
                Id = 16,
                Date = new DateOnly(2026, 12, 17),
                HeureDebut = new TimeOnly(11, 0),
                HeureFin = new TimeOnly(15, 0),
                Cause = "Élagage des arbres et remplacement des câbles électriques à ANTSOBOLO",
                Lieu = "ANDRALANITRA - ANTSOBOLO",
                Equipe = "Équipe Élagage 6",
                Statut = "Programmé"
            }
        );

        modelBuilder.Entity<Equipe>().HasData(
            new Equipe { Id = 1, Nom = "Équipe Élagage 1", Disponible = false, Lieu = "TSARAHASINA - BETSIZARAINA" },
            new Equipe { Id = 2, Nom = "Équipe Élagage 2", Disponible = false, Lieu = "MALAZA - VOLOTARA - BEVALALA - AMBOHIMANALA - MAHALAVOLONA" },
            new Equipe { Id = 3, Nom = "Équipe Poteaux 1", Disponible = false, Lieu = "SOAVINIMERINA - AMBOHITRANTENAINA - AMBOHITRANDRIAMANJAKA" },
            new Equipe { Id = 4, Nom = "Équipe Réseau 1", Disponible = false, Lieu = "AMBOHITRINIMANGA - ANOSY AVARATRA" },
            new Equipe { Id = 5, Nom = "Équipe Poteaux 2", Disponible = false, Lieu = "AMBOHIMARINA - ANTANAMBAO AMBOHIMANGA ROVA" },
            new Equipe { Id = 6, Nom = "Équipe Maintenance 1", Disponible = false, Lieu = "AMBODIVONA - ANKORONDRANO - ANDRANOMAHERY - ALAROBIA - MORARANO - IVANDRY" },
            new Equipe { Id = 7, Nom = "Équipe Élagage 3", Disponible = false, Lieu = "SOCIÉTÉ SODEAM ANKORONDRANO" },
            new Equipe { Id = 8, Nom = "Équipe Poteaux 3", Disponible = false, Lieu = "SOAVIMASOANDRO - IVATO" },
            new Equipe { Id = 9, Nom = "Équipe Élagage 4", Disponible = false, Lieu = "ANKANDRINA - SOAMANANDRARINY - AMBATOMARO - AMBOHIDAHY - ANKADINDRAMAMY - MAHAZO" },
            new Equipe { Id = 10, Nom = "Équipe Réseau 2", Disponible = false, Lieu = "ANTANETIKELY - AMBOHIJOKY - ANTABOAKA - ANTAKIKY" },
            new Equipe { Id = 11, Nom = "Équipe Maintenance 2", Disponible = false, Lieu = "AMBATOLAMPY - ANTEHIROKA" },
            new Equipe { Id = 12, Nom = "Équipe Élagage 5", Disponible = false, Lieu = "AMPANARIVONY" },
            new Equipe { Id = 13, Nom = "Équipe Maintenance 3", Disponible = false, Lieu = "AMBOHITSOA - IVANJA" },
            new Equipe { Id = 14, Nom = "Équipe Réseau 3", Disponible = false, Lieu = "ANTANETIKELY - AMBOHIJOKY - ANTABOAKA - ANTAKIKY" },
            new Equipe { Id = 15, Nom = "Équipe Maintenance 4", Disponible = false, Lieu = "MANDROMENA - MAHABO - ANDOHARANOFOTSY" },
            new Equipe { Id = 16, Nom = "Équipe Élagage 6", Disponible = false, Lieu = "ANDRALANITRA - ANTSOBOLO" },
            new Equipe { Id = 17, Nom = "Équipe Eau 1", Disponible = true },
            new Equipe { Id = 18, Nom = "Équipe Eau 2", Disponible = true },
            new Equipe { Id = 19, Nom = "Équipe Secours 1", Disponible = true }
        );
    }
}
