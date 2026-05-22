using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentXpress.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public DateTime? DateRetour { get; set; }
        public string Statut { get; set; } = "Active";

        public int VoitureId { get; set; }
        public int UtilisateurId { get; set; }

        public float MontantLocation { get; set; }

        [ValidateNever]
        public virtual Voiture Voiture { get; set; }

        [ValidateNever]
        public virtual Utilisateur Utilisateur { get; set; }

        [ValidateNever]
        public virtual Caution? Caution { get; set; }

        [ValidateNever]
        public virtual Penalite? Penalite { get; set; }

        [ValidateNever]
        public virtual Paiement? Paiement { get; set; }

        [ValidateNever]
        public virtual Avis? Avis { get; set; }

        public DateTime DateReservation { get; set; } = DateTime.Now;

        // Propriétés calculées pour le retour
        [NotMapped]
        public int JoursRetard => DateRetour.HasValue && DateRetour.Value > DateFin
            ? (DateRetour.Value - DateFin).Days
            : 0;

        [NotMapped]
        public bool EstEnRetard => JoursRetard > 0;

        public Reservation()
        {
        }

        public Reservation(DateTime dateDebut, DateTime dateFin, int voitureId, int utilisateurId, float prixParJour)
        {
            DateDebut = dateDebut;
            DateFin = dateFin;
            VoitureId = voitureId;
            UtilisateurId = utilisateurId;

            int jours = (DateFin - DateDebut).Days;
            MontantLocation = jours * prixParJour;
        }
    }
}
