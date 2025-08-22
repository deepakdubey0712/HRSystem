using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using HRSystem.MVC.DTO;
using QuestPdfDocument = QuestPDF.Fluent.Document;
namespace HRSystem.MVC.Helpers
{
    public class PdfGenerator
    {

        private readonly IWebHostEnvironment _env;

        public PdfGenerator(IWebHostEnvironment env)
        {
            _env = env;
        }


        public byte[] GeneratePayslipPdf(PayslipResponseDTO payslip)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var logoPath = Path.Combine(_env.WebRootPath, "images", "logo-placeholder.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Row(row =>
                    {
                        if (File.Exists(logoPath))
                            row.ConstantItem(60).Image(logoPath);
                        else
                            row.ConstantItem(60).Height(60); // fallback space

                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("HR System Payslip").Bold().FontSize(18);
                            col.Item().Text($"Employee: {payslip.EmployeeName}");
                            col.Item().Text($"Date: {DateTime.Now:dd MMM yyyy}");
                        });
                    });

                    // ... rest of your layout
                });
            }).GeneratePdf();
        }
    }

}

