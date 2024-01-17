using Microsoft.AspNetCore.Components;
using VeraxShield.composants.formulaires.modeles;
using VeraxShield.factories;
using VeraxShield.modele.utilisateurs;
using VeraxShield.services.UtilisateursDataService;
using VeraxShield.composants.modals;

namespace VeraxShield.composants.affichages.utilisateurs
{
    public partial class DatagridUtilisateurs
    {
        [Inject]
		private IUtilisateursDataService utilisateursDataService { get; set; }

		public static List<Utilisateur> Utilisateurs { get; set; }

		[Inject]
		private NavigationManager NavigationManager { get; set; }

		[Inject]
		private DonneurEtat DonneurEtat {get; set;}

		private Utilisateur? utilisateurSelectionne;

		[Parameter]
		public ModalSuppressionUtilisateur Modal {get; set;}

		protected override async Task OnInitializedAsync()
		{
            //await this.utilisateursDataService.resetDataUtilisateurs();

			this.utilisateurSelectionne = null;
            DatagridUtilisateurs.Utilisateurs = await this.utilisateursDataService.getAllUtilisateurs();
			await base.OnInitializedAsync();
		}

        private async Task HandleUtilisateurSupprime()
        {
            DatagridUtilisateurs.Utilisateurs = await this.utilisateursDataService.getAllUtilisateurs();
            StateHasChanged(); // Actualiser la vue
        }

		public async Task fermetureModal(bool val) {

			if (val) {
				await this.supprimerUtilisateur(this.utilisateurSelectionne);
			}
		}

		public async Task supprimerUtilisateur(Utilisateur u)
		{
			await this.utilisateursDataService.SupprimerUtilisateur(u);
			DatagridUtilisateurs.Utilisateurs = await this.utilisateursDataService.getAllUtilisateurs();
			
			this.NavigationManager.NavigateTo("/utilisateurs/liste");
		}

		public async Task afficherModal()
		{
			if (this.Modal != null) {
				await this.Modal.afficher();
			}
		}

		public void modifierUtilisateur()
		{
			if (this.utilisateurSelectionne != null)
			{
				this.NavigationManager.NavigateTo("/utilisateurs/modifier/" + utilisateurSelectionne.Pseudo);
			}
		}

		public async Task onClickBoutonSuppression(String Pseudo)
		{
			this.utilisateurSelectionne = await this.utilisateursDataService.getUtilisateurFromPseudo(Pseudo);
			if (this.DonneurEtat._utilisateurCourant.Pseudo != this.utilisateurSelectionne.Pseudo)
			{
				await this.afficherModal();
			}
		}

		public async Task onClickBoutonModification(String Pseudo)
		{
			this.utilisateurSelectionne = await this.utilisateursDataService.getUtilisateurFromPseudo(Pseudo);
			this.modifierUtilisateur();
		}

		public async Task boutonclick()
		{
			NavigationManager.NavigateTo("/utilisateurs/ajouter");
		}
    }
}