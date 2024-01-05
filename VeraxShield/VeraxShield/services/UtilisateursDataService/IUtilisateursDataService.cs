using VeraxShield.modele.utilisateurs;

namespace VeraxShield.services.UtilisateursDataService
{
	public interface IUtilisateursDataService
	{
		public Task<List<Utilisateur>> getAllUtilisateurs();

	}
}
