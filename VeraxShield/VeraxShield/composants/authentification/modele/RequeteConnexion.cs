using System.ComponentModel.DataAnnotations;

namespace VeraxShield.composants.formulaires.modeles
{
    public class RequeteConnexion
    {
        [Required]
        public string MotDePasse { get; set; }

        [Required]
        public string Nom { get; set; }
    }
}
