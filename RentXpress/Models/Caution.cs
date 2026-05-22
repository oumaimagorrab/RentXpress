using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RentXpress.Models
{
    public class Caution
    {
        public int Id { get; set; }
        public float Montant { get; set; }

        public bool EstRemboursee { get; set; } = false;

        public int ReservationId { get; set; }

        [ValidateNever]
        public virtual Reservation Reservation { get; set; }


    }
}
