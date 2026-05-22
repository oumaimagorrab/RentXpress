using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace RentXpress.Models
{
    public class Avis
    {
        public int Id { get; set; }

        [Range(1, 5)]
        public int note { get; set; }

        public int ReservationId { get; set; }

        [ValidateNever]
        public virtual Reservation Reservation { get; set; }

    }
}
