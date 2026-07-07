using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MulyaMandiriTour.Services;

namespace MulyaMandiriTour.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly ReportService _reportService;
        private readonly PdfReportService _pdfService;

        public ReportController(
            ReportService reportService,
            PdfReportService pdfService)
        {
            _reportService = reportService;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalRevenue =
                await _reportService.GetTotalRevenueAsync();

            return View();
        }

        public async Task<IActionResult> TransactionReport()
        {
            var data = await _reportService.GetBookingReportAsync();
            return View(data);
        }

        public async Task<IActionResult> ExportTransactionPdf()
        {
            var data = await _reportService.GetBookingReportAsync();

            var pdf = _pdfService.GenerateTransactionReport(data);

            return File(
                pdf,
                "application/pdf",
                "LaporanTransaksi.pdf");
        }
    }
}