(() => {
    const cloche = document.getElementById("cloche-notifications");
    const compteur = document.getElementById("cloche-compteur");
    if (!cloche || !compteur) return;

    let derniereId = null;
    let nonLuesConnues = null;

    function afficherToast(titre, message) {
        document.getElementById("notification-toast")?.remove();
        const toast = document.createElement("div");
        toast.id = "notification-toast";
        toast.className = "notification-toast";
        const contenu = document.createElement("a");
        contenu.href = "/Notifications";
        contenu.className = "notification-toast-contenu";
        const fort = document.createElement("strong");
        fort.textContent = titre;
        const texte = document.createElement("p");
        texte.textContent = message;
        contenu.append(fort, texte);
        const fermer = document.createElement("button");
        fermer.type = "button";
        fermer.className = "notification-toast-fermer";
        fermer.textContent = "×";
        fermer.setAttribute("aria-label", "Fermer");
        fermer.addEventListener("click", () => toast.remove());
        toast.append(contenu, fermer);
        document.body.appendChild(toast);
        setTimeout(() => toast.remove(), 6000);
    }

    async function verifier() {
        try {
            const reponse = await fetch("/Notifications/Compteur", { headers: { "Accept": "application/json" } });
            if (!reponse.ok) return;
            const donnees = await reponse.json();
            compteur.textContent = donnees.nonLues > 99 ? "99+" : String(donnees.nonLues);
            compteur.style.display = donnees.nonLues > 0 ? "" : "none";
            if (derniereId !== null && donnees.derniereId !== derniereId && donnees.nonLues > nonLuesConnues) {
                afficherToast(donnees.dernierTitre, donnees.dernierMessage);
                cloche.classList.remove("cloche-sonne");
                void cloche.offsetWidth;
                cloche.classList.add("cloche-sonne");
            }
            derniereId = donnees.derniereId;
            nonLuesConnues = donnees.nonLues;
        } catch {
        }
    }

    verifier();
    setInterval(verifier, 4000);
})();
