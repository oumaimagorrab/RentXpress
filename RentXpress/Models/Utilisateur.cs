using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace RentXpress.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom ne doit pas dépasser 100 caractères")]
        [Display(Name = "Nom complet")]
        // Validation personnalisée : pas de chiffres dans le nom
        [RegularExpression(@"^[^\d]*$", ErrorMessage = "Le nom ne doit pas contenir de chiffres")]
        public string Nom { get; set; }

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [MinLength(6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères")]
        // Validation : au moins 1 caractère spécial
        [RegularExpression(@"^(?=.*[!@#$%^&*()_+\-=\[\]{};:'""\\|,.<<>\/?]).+$",
        ErrorMessage = "Le mot de passe doit contenir au moins un caractère spécial (!@#$%^&*...)")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string MotDePasse { get; set; }

        [Required(ErrorMessage = "Le numéro de téléphone est obligatoire")]
        [Phone(ErrorMessage = "Format de téléphone invalide")]
        [StringLength(15, MinimumLength = 8, ErrorMessage = "Le téléphone doit avoir entre 8 et 15 chiffres")]
        [Display(Name = "Numéro de téléphone")]
        public string Telephone { get; set; }
        public string Role { get; set; }

        [ValidateNever]
        public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    }
}