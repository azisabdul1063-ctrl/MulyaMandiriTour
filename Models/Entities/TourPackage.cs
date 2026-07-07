using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MulyaMandiriTour.Models.Entities
{
    public class TourPackage
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama paket wajib diisi")]
        [StringLength(100)]
        public string PackageName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Harga paket wajib diisi")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Durasi wajib diisi")]
        [Range(1, 365)]
        public int Duration { get; set; } // Hari

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}