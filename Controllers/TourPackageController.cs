using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MulyaMandiriTour.Data;
using MulyaMandiriTour.Models.Entities;

namespace MulyaMandiriTour.Controllers
{
    [Authorize]
    public class TourPackageController : Controller
    {
        private readonly AppDbContext _context;

        public TourPackageController(AppDbContext context)
        {
            _context = context;
        }

        // LIST
        public async Task<IActionResult> Index()
        {
            var data = await _context.TourPackages.ToListAsync();
            return View(data);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        public async Task<IActionResult> Create(TourPackage model)
        {
            _context.TourPackages.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int id)
        {
            var data = await _context.TourPackages.FindAsync(id);
            return View(data);
        }

        // EDIT POST
        [HttpPost]
        public async Task<IActionResult> Edit(TourPackage model)
        {
            _context.TourPackages.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.TourPackages.FindAsync(id);
            _context.TourPackages.Remove(data);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}