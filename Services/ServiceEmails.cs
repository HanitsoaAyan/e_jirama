using System.Net;
using System.Net.Mail;

namespace e_JIRAMA.Services;

public class ServiceEmails
{
    private readonly IConfiguration _config;
    private readonly ILogger<ServiceEmails> _log;

    public ServiceEmails(IConfiguration config, ILogger<ServiceEmails> log)
    {
        _config = config;
        _log = log;
    }

    public async Task Envoyer(string? destinataire, string nom, string titre, string message, string lien)
    {
        var hote = _config["Email:Hote"];
        var utilisateur = _config["Email:Utilisateur"];
        var motDePasse = _config["Email:MotDePasse"];
        if (string.IsNullOrWhiteSpace(destinataire) || string.IsNullOrWhiteSpace(hote)
            || string.IsNullOrWhiteSpace(utilisateur) || string.IsNullOrWhiteSpace(motDePasse))
        {
            return;
        }
        var url = (_config["Email:UrlSite"] ?? "http://localhost:5000").TrimEnd('/') + lien;
        try
        {
            using var smtp = new SmtpClient(hote, int.TryParse(_config["Email:Port"], out var p) ? p : 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(utilisateur, motDePasse),
                Timeout = 10000
            };
            using var mail = new MailMessage
            {
                From = new MailAddress(_config["Email:Expediteur"] ?? utilisateur, "e-JIRAMA"),
                Subject = $"e-JIRAMA : {titre}",
                IsBodyHtml = true,
                Body = $"""
                    <div style="font-family:Arial,sans-serif;max-width:560px;margin:auto;color:#12212e">
                        <div style="background:#062a44;color:white;padding:18px 22px;border-radius:14px 14px 0 0">
                            <strong style="font-size:20px">e-JIRAMA</strong>
                            <div style="opacity:.8;font-size:13px">Jiro sy Rano Malagasy</div>
                        </div>
                        <div style="border:1px solid #dbe4ec;border-top:0;padding:22px;border-radius:0 0 14px 14px">
                            <p>Bonjour {WebUtility.HtmlEncode(nom)},</p>
                            <h2 style="color:#062a44">{WebUtility.HtmlEncode(titre)}</h2>
                            <p>{WebUtility.HtmlEncode(message).Replace("\n", "<br />")}</p>
                            <p>Connectez-vous à la plateforme pour vérifier les détails.</p>
                            <p><a href="{url}" style="display:inline-block;background:#f5b301;color:#12212e;font-weight:bold;padding:12px 20px;border-radius:999px;text-decoration:none">Vérifier sur e-JIRAMA</a></p>
                            <p style="color:#64748b;font-size:12px">Message automatique e-JIRAMA, ne pas répondre.</p>
                        </div>
                    </div>
                    """
            };
            mail.To.Add(destinataire);
            await smtp.SendMailAsync(mail);
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "Email non envoyé à {Destinataire}", destinataire);
        }
    }
}
