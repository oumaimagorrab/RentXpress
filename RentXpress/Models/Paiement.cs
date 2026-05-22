using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RentXpress.Models
{
    public class Paiement
    {
        public int Id { get; set; }
        public float Montant { get; set; }
        public DateTime DatePaiement { get; set; }

        public int ReservationId { get; set; }

        [ValidateNever]
        public virtual Reservation Reservation { get; set; }
    }
}
