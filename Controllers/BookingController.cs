using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MulyaMandiriTour.Data;
using MulyaMandiriTour.Models.Entities;
using MulyaMandiriTour.Models.ViewModels;
using MulyaMandiriTour.Services;

namespace MulyaMandiriTour.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly AppDbContext _context;
        private readonly BookingService _service;

        public BookingController(AppDbContext context, BookingService service)
        {
            _context = context;
            _service = service;
        }

        // LIST
        public async Task<IActionResult> Index()
        {
            var data = await _context.Bookings
                .Include(x => x.Customer)
                .Include(x => x.TourPackage)
                .ToListAsync();

            return View(data);
        }

        // CREATE GET
        public IActionResult Create()
        {
            var model = new BookingViewModel
            {
                Customers = _context.Customers.ToList(),
                TourPackages = _context.TourPackages.ToList()
            };

            return View(model);
        }

        // CREATE POST
        [HttpPost]
        public async Task<IActionResult> Create(BookingViewModel model)
        {
            var total = _service.CalculateTotal(model.TourPackageId, model.QtyPerson);

            var booking = new Booking
            {
                CustomerId = model.CustomerId,
                TourPackageId = model.TourPackageId,
                QtyPerson = model.QtyPerson,
                TotalPrice = total,
                BookingDate = DateTime.Now
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var data = await _context.Bookings
                .Include(x => x.Customer)
                .Include(x => x.TourPackage)
                .FirstOrDefaultAsync(x => x.Id == id);

            return View(data);
        }
    }
}