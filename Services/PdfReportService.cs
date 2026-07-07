using MulyaMandiriTour.Models.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MulyaMandiriTour.Services
{
    public class PdfReportService
    {
        public byte[] GenerateTransactionReport(List<Booking> bookings)
        {
            decimal totalRevenue = bookings.Sum(x => x.TotalPrice);

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);

                    // HEADER
                    page.Header().Column(header =>
                    {
                        header.Item()
                            .AlignCenter()
                            .Text("MULYA MANDIRI TOUR")
                            .FontSize(24)
                            .Bold()
                            .FontColor("#1F3D2B");

                        header.Item()
                            .AlignCenter()
                            .Text("Travel Management System")
                            .FontSize(11);

                        header.Item()
                            .PaddingTop(10)
                            .LineHorizontal(1);
                    });

                    // CONTENT
                    page.Content().PaddingVertical(15).Column(col =>
                    {
                        col.Item()
                            .AlignCenter()
                            .Text("LAPORAN TRANSAKSI BOOKING")
                            .FontSize(16)
                            .Bold();

                        col.Item().PaddingTop(5);

                        col.Item()
                            .Text($"Tanggal Cetak : {DateTime.Now:dd MMMM yyyy}");

                        col.Item().PaddingVertical(15);

                        if (bookings == null || !bookings.Any())
                        {
                            col.Item()
                                .AlignCenter()
                                .Text("Tidak ada data transaksi.");
                            return;
                        }

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(35);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.ConstantColumn(60);
                                columns.ConstantColumn(100);
                            });

                            // HEADER
                            table.Header(header =>
                            {
                                header.Cell().Border(1).Padding(5)
                                    .Background("#1F3D2B")
                                    .Text("No")
                                    .FontColor(Colors.White)
                                    .Bold();

                                header.Cell().Border(1).Padding(5)
                                    .Background("#1F3D2B")
                                    .Text("Customer")
                                    .FontColor(Colors.White)
                                    .Bold();

                                header.Cell().Border(1).Padding(5)
                                    .Background("#1F3D2B")
                                    .Text("Paket")
                                    .FontColor(Colors.White)
                                    .Bold();

                                header.Cell().Border(1).Padding(5)
                                    .Background("#1F3D2B")
                                    .Text("Qty")
                                    .FontColor(Colors.White)
                                    .Bold();

                                header.Cell().Border(1).Padding(5)
                                    .Background("#1F3D2B")
                                    .Text("Total")
                                    .FontColor(Colors.White)
                                    .Bold();
                            });

                            int no = 1;

                            foreach (var item in bookings)
                            {
                                table.Cell().Border(1).Padding(5)
                                    .Text(no++.ToString());

                                table.Cell().Border(1).Padding(5)
                                    .Text(item.Customer?.Name ?? "-");

                                table.Cell().Border(1).Padding(5)
                                    .Text(item.TourPackage?.PackageName ?? "-");

                                table.Cell().Border(1).Padding(5)
                                    .Text(item.QtyPerson.ToString());

                                table.Cell().Border(1).Padding(5)
                                    .Text($"Rp {item.TotalPrice:N0}");
                            }
                        });

                        col.Item().PaddingTop(20);

                        col.Item()
                            .AlignRight()
                            .Text($"Total Pendapatan : Rp {totalRevenue:N0}")
                            .Bold()
                            .FontSize(13)
                            .FontColor("#1F3D2B");

                        col.Item().PaddingTop(60);

                        col.Item()
                            .AlignRight()
                            .Text("Mengetahui,");

                        col.Item()
                            .AlignRight()
                            .Text("Pimpinan Mulya Mandiri Tour");

                        col.Item().PaddingTop(60);

                        col.Item()
                            .AlignRight()
                            .Text("(________________________)");
                    });

                    // FOOTER
                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Dicetak pada ");
                            text.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                                .Bold();
                        });
                });
            })
            .GeneratePdf();
        }
    }
}