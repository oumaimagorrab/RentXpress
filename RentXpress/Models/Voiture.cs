using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RentXpress.Models
{
    public class Voiture
    {
        public int Id { get; set; }
        public string Marque { get; set; }
        public string Modele { get; set; }
        public string Immatriculation { get; set; }
        public string Status { get; set; }
        public float PrixParJour { get; set; }
        public DateTime ProchainMaintenance { get; set; }
        public string? ImageUrl { get; set; }

        [ValidateNever]
        public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

        [ValidateNever]
        public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();


    }
}
