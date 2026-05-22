using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RentXpress.Models
{
    public class Penalite
    {
        public int Id { get; set; }
        public float Montant { get; set; }

        public int NbJoursRetard { get; set; }

        public int ReservationId { get; set; }

        [ValidateNever]
        public virtual Reservation Reservation { get; set; }
       
    }
}
