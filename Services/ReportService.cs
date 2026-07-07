using Microsoft.EntityFrameworkCore;
using MulyaMandiriTour.Data;
using MulyaMandiriTour.Models.Entities;

namespace MulyaMandiriTour.Services
{
    public class ReportService
    {
        private readonly AppDbContext _context;

        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Booking>> GetBookingReportAsync()
        {
            return await _context.Bookings
                .Include(x => x.Customer)
                .Include(x => x.TourPackage)
                .OrderByDescending(x => x.BookingDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            return await _context.Bookings
                .SumAsync(x => x.TotalPrice);
        }
    }
}