namespace VeraxShield.modele.utilisateurs
{
	public class Utilisateur
	{
		private String Pseudo {  get; set; }
		private String Mail { get; set; }
		private String Nom {  get; set; }
		private String Prenom { get; set; }
		private String Role { get; set; }
		private String Mdp { get; set; }

		private Boolean IsBan { get; set; }

		public Utilisateur (String Pseudo, String Nom, String Prenom, String Role, String Mdp, String Mail, Boolean IsBan)
		{
			this.Pseudo = Pseudo;
			this.Nom = Nom;
			this.Prenom = Prenom;
			this.Role = Role;
			this.Mdp = Mdp;
			this.Mail = Mail;
			this.IsBan = IsBan;
		}
	}
}
