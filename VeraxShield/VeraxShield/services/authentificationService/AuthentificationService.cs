using System.Security.Claims;
using VeraxShield.composants.formulaires.modeles;
using VeraxShield.services.UtilisateursDataService;

public class AuthentificationService : IAuthentificationService
{

    private static readonly List<AppUtilisateur> utilisateursApplication;
    private static IUtilisateursDataService _utilisateursDataService {  get; set; }



    static AuthentificationService() 
    {

        utilisateursApplication = new List<AppUtilisateur>();
        utilisateursApplication.Add(new AppUtilisateur("Admin", "Compte", "Admin", "compte@admin.fr", "Admin", "admin"));
    }

    public void Connexion(RequeteConnexion requete)
    {
        var utilisateur = utilisateursApplication.FirstOrDefault(w => w.Pseudo == requete.Pseudo && w.MotDePasse == requete.MotDePasse);

        if (utilisateur == null)
        {
            throw new Exception("Pseudo ou mot de passe invalide ! ");
        }
    }

    public UtilisateurCourant GetUtilisateur(string nom)
    {
        var utilisateur = utilisateursApplication.FirstOrDefault(w => w.Pseudo == nom);

        if (utilisateur == null)
        {
            throw new Exception("Pseudo ou mot de passe invalide !");
        }

        var claims = new List<Claim>();
        claims.AddRange(utilisateur.Roles.Select(s => new Claim(ClaimTypes.Role, s)));

        return new UtilisateurCourant
        {
            EstAuthentifie = true,
            Pseudo = utilisateur.Pseudo,
            Claims = claims.ToDictionary(c => c.Type, c => c.Value)
        };
    }

    public void Inscription(RequeteInscription requete)
    {
         utilisateursApplication.Add(new AppUtilisateur(requete.Pseudo, requete.Nom, requete.Prenom, 
             requete.Mail, requete.MotDePasse, "invite"));
    }
}