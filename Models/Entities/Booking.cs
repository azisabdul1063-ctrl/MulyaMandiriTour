using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MulyaMandiriTour.Models.Entities
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        [Required]
        public int TourPackageId { get; set; }

        [ForeignKey("TourPackageId")]
        public TourPackage TourPackage { get; set; }

        [Required]
        public int QtyPerson { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;
    }
}