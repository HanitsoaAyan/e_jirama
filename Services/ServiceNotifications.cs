using Microsoft.AspNetCore.Identity;
using e_JIRAMA.Data;
using e_JIRAMA.Models;

namespace e_JIRAMA.Services;

public class ServiceNotifications
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;
    private readonly ServiceEmails _emails;
    private static readonly string[] TypesEmail = { "Coupure", "Réparation", "Facture", "Avertissement" };

    public ServiceNotifications(ApplicationDbContext db, UserManager<ApplicationUser> users, ServiceEmails emails)
    {
        _db = db;
        _users = users;
        _emails = emails;
    }

    public async Task Notifier(string utilisateurId, string type, string titre, string message, string lien)
    {
        _db.Notifications.Add(new Notification
        {
            UtilisateurId = utilisateurId,
            Type = type,
            Titre = titre,
            Message = message,
            Lien = lien
        });
        await _db.SaveChangesAsync();
        if (TypesEmail.Contains(type))
        {
            var utilisateur = await _users.FindByIdAsync(utilisateurId);
            if (utilisateur is not null)
            {
                await _emails.Envoyer(utilisateur.Email, utilisateur.NomComplet, titre, message, lien);
            }
        }
    }

    public async Task NotifierTousLesClients(string type, string titre, string message, string lien, string? lieux = null, string? titreUrgent = null)
    {
        var clients = await _users.GetUsersInRoleAsync("Client");
        foreach (var client in clients)
        {
            var concerne = !string.IsNullOrWhiteSpace(client.Quartier)
                && lieux is not null
                && lieux.Contains(client.Quartier.Trim(), StringComparison.OrdinalIgnoreCase);
            _db.Notifications.Add(new Notification
            {
                UtilisateurId = client.Id,
                Type = type,
                Titre = concerne && titreUrgent is not null ? titreUrgent : titre,
                Message = message,
                Lien = lien
            });
        }
        await _db.SaveChangesAsync();
        if (TypesEmail.Contains(type))
        {
            foreach (var client in clients)
            {
                var concerne = !string.IsNullOrWhiteSpace(client.Quartier)
                    && lieux is not null
                    && lieux.Contains(client.Quartier.Trim(), StringComparison.OrdinalIgnoreCase);
                await _emails.Envoyer(client.Email, client.NomComplet,
                    concerne && titreUrgent is not null ? titreUrgent : titre, message, lien);
            }
        }
    }

    public Task FactureEnvoyee(Facture facture)
    {
        var mois = new[] { "", "Janvier", "Février", "Mars", "Avril", "Mai", "Juin", "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre" }[facture.Mois];
        return Notifier(facture.UtilisateurId, "Facture",
            $"Nouvelle facture de {mois} {facture.Annee}",
            $"La JIRAMA vient de vous envoyer la facture {facture.Numero}.\nÉlectricité : {facture.ElectriciteConsommation:0} kWh, {facture.ElectriciteMontant:0} Ar.\nEau : {facture.EauConsommation:0} m³, {facture.EauMontant:0} Ar.\nRedevance et taxes : {facture.Redevance + facture.Taxes:0} Ar.\nTotal à payer : {facture.NetAPayer:0} Ar, avant le {facture.DateLimitePaiement:dd/MM/yyyy}.",
            "/Factures");
    }

    public async Task PlainteMiseAJour(Plainte plainte)
    {
        if (plainte.Anonyme || string.IsNullOrWhiteSpace(plainte.UtilisateurId))
        {
            return;
        }
        await Notifier(plainte.UtilisateurId, "Plainte",
            $"Votre plainte {plainte.Ticket} : {plainte.Statut}",
            string.IsNullOrWhiteSpace(plainte.Reponse)
                ? $"Le statut de votre plainte « {plainte.Type} » est maintenant : {plainte.Statut}."
                : plainte.Reponse,
            "/Plaintes");
    }

    public Task SignalementMisAJour(Signalement signalement)
    {
        var message = string.IsNullOrWhiteSpace(signalement.Reponse)
            ? $"Le statut de votre signalement « {signalement.Type} » est maintenant : {signalement.Statut}."
            : signalement.Reponse;
        if (signalement.DateReparationPrevue is not null)
        {
            message += $" Réparation prévue le {signalement.DateReparationPrevue.Value:dd/MM/yyyy}.";
        }
        return Notifier(signalement.UtilisateurId, "Signalement",
            $"Votre signalement « {signalement.Type} » : {signalement.Statut}",
            message,
            "/Signalements");
    }

    public Task CoupureAnnoncee(Coupure coupure, bool nouvelle)
    {
        var heures = coupure.HeureDebut is null ? "" : $" de {coupure.HeureDebut:HH:mm} à {coupure.HeureFin:HH:mm}";
        var quoi = coupure.Type == "Eau" ? "Coupure d'eau" : "Coupure d'électricité";
        return NotifierTousLesClients("Coupure",
            nouvelle ? $"{quoi} annoncée" : $"{quoi} : avis modifié",
            $"{quoi} le {coupure.Date:dd/MM/yyyy}{heures}. Quartier : {coupure.Quartier}. Endroits : {coupure.Endroit}. Motif : {coupure.Motif}.",
            "/Service",
            $"{coupure.Quartier} {coupure.Endroit}",
            $"{quoi} dans votre quartier");
    }

    public Task CoupureAnnulee(Coupure coupure)
    {
        var quoi = coupure.Type == "Eau" ? "Coupure d'eau" : "Coupure d'électricité";
        return NotifierTousLesClients("Coupure",
            $"{quoi} annulée",
            $"La coupure du {coupure.Date:dd/MM/yyyy} à {coupure.Quartier} n'aura pas lieu.",
            "/Service",
            $"{coupure.Quartier} {coupure.Endroit}",
            $"{quoi} annulée dans votre quartier");
    }

    public Task ReparationAnnoncee(ServiceJirama service, bool nouvelle)
    {
        var heures = service.HeureDebut is null ? "" : $" de {service.HeureDebut:HH:mm} à {service.HeureFin:HH:mm}";
        return NotifierTousLesClients("Réparation",
            nouvelle ? "Nouvelle réparation programmée" : "Réparation : avis modifié",
            $"{service.Cause} le {service.Date:dd/MM/yyyy}{heures} à {service.Lieu}. Équipe : {service.Equipe}.",
            "/Service",
            service.Lieu,
            "Réparation dans votre quartier");
    }

    public Task ReparationAnnulee(ServiceJirama service)
    {
        return NotifierTousLesClients("Réparation",
            "Réparation annulée",
            $"La réparation du {service.Date:dd/MM/yyyy} à {service.Lieu} ({service.Cause}) a été supprimée, elle n'aura pas lieu.",
            "/Service",
            service.Lieu,
            "Réparation annulée dans votre quartier");
    }

    public Task EquipeAnnoncee(Equipe equipe, bool nouvelle)
    {
        var etat = equipe.Disponible ? "libre et disponible" : "occupée, en service";
        var lieu = string.IsNullOrWhiteSpace(equipe.Lieu) ? "" : $" Lieu : {equipe.Lieu}.";
        return NotifierTousLesClients("Équipe",
            nouvelle ? $"Nouvelle équipe : {equipe.Nom}" : $"Équipe {equipe.Nom} : {(equipe.Disponible ? "libre" : "occupée")}",
            $"L'équipe {equipe.Nom} est maintenant {etat}.{lieu}",
            "/Service",
            equipe.Lieu,
            $"Équipe {equipe.Nom} dans votre quartier");
    }

    public Task EquipeSupprimee(Equipe equipe)
    {
        return NotifierTousLesClients("Équipe",
            $"Équipe {equipe.Nom} supprimée",
            $"L'équipe {equipe.Nom} n'existe plus dans les équipes JIRAMA.",
            "/Service");
    }

    public Task FactureSupprimee(Facture facture)
    {
        var mois = new[] { "", "Janvier", "Février", "Mars", "Avril", "Mai", "Juin", "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre" }[facture.Mois];
        var message = facture.Statut == "Payée"
            ? $"La facture {facture.Numero} de {mois} {facture.Annee} ({facture.Total:0} Ar, déjà payée) a été supprimée par l'administration. Vous n'avez rien à faire."
            : $"La facture {facture.Numero} de {mois} {facture.Annee} ({facture.NetAPayer:0} Ar) a été supprimée : elle contenait une erreur. Ne la payez pas, même si vous l'avez reçue par email. Une facture corrigée vous sera envoyée si nécessaire.";
        return Notifier(facture.UtilisateurId, "Facture",
            $"Facture de {mois} {facture.Annee} supprimée, ne payez pas",
            message,
            "/Factures");
    }
}
