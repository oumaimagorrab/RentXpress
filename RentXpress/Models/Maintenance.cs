using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RentXpress.Models
{
    public class Maintenance
    {
        public int Id { get; set; }
        public int VoitureId { get; set; }
        public DateTime DateMaintenance { get; set; }
        public string Type { get; set; }

        [ValidateNever]
        public virtual Voiture Voiture { get; set; }

        public bool EstProche()
        {
            return DateMaintenance <= DateTime.Now.AddDays(14);
        }
    }
}
