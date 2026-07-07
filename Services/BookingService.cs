using MulyaMandiriTour.Data;
using MulyaMandiriTour.Models.Entities;

namespace MulyaMandiriTour.Services
{
    public class BookingService
    {
        private readonly AppDbContext _context;

        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        public decimal CalculateTotal(int tourPackageId, int qty)
        {
            var paket = _context.TourPackages.Find(tourPackageId);

            if (paket == null)
                return 0;

            return paket.Price * qty;
        }
    }
}