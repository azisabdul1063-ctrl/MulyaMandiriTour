using MulyaMandiriTour.Models.Entities;

namespace MulyaMandiriTour.Models.ViewModels
{
    public class BookingViewModel
    {
        public int CustomerId { get; set; }
        public int TourPackageId { get; set; }
        public int QtyPerson { get; set; }

        public List<Customer>? Customers { get; set; }
        public List<TourPackage>? TourPackages { get; set; }
    }
}