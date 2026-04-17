//using HorizonFutureVest.Application.Services;
using HorizonFutureVest.Infrastructure.Services;
using HorizonFutureVest.Persistence;
using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml; // NuGet: EPPlus
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;


namespace HorizonFutureVest.Web.Controllers
{
    public class ReportsController : Controller
    {
        private readonly SimulationService _simulationService;
        private readonly ApplicationDbContext _context;

        public ReportsController(SimulationService simulationService, ApplicationDbContext context)
        {
            _simulationService = simulationService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Countries = await _context.Countries.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(int countryId, int year)
        {
            var result = await _simulationService.GetDetailedSimulationAsync(countryId, year);
            if (result == null)
            {
                ViewBag.Message = "No hay datos suficientes.";
                ViewBag.Countries = await _context.Countries.ToListAsync();
                return View();
            }
            return View("Report", result);
        }


        
         [HttpGet]
    public async Task<IActionResult> ExportExcel(int countryId, int year)
    {
        var result = await _simulationService.GetDetailedSimulationAsync(countryId, year);
        if (result == null) return NotFound();

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Reporte");

        ws.Cells[1, 1].Value = "País";
        ws.Cells[1, 2].Value = result.CountryName;
        ws.Cells[2, 1].Value = "Año";
        ws.Cells[2, 2].Value = result.Year;
        ws.Cells[3, 1].Value = "Tasa Retorno";
        ws.Cells[3, 2].Value = result.ReturnRate;

        ws.Cells[5, 1].Value = "Indicador";
        ws.Cells[5, 2].Value = "Valor";
        ws.Cells[5, 3].Value = "Peso";
        ws.Cells[5, 4].Value = "Más alto mejor";

        int row = 6;
        foreach (var d in result.Details)
        {
            ws.Cells[row, 1].Value = d.Indicator;
            ws.Cells[row, 2].Value = d.Value;
            ws.Cells[row, 3].Value = d.Weight;
            ws.Cells[row, 4].Value = d.HigherIsBetter ? "Sí" : "No";
            row++;
        }

        var stream = new MemoryStream(package.GetAsByteArray());
        return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte.xlsx");
    }



        /*
        
        [HttpGet]
        public async Task<IActionResult> ExportExcel(int countryId, int year)
        {
            var result = await _simulationService.GetDetailedSimulationAsync(countryId, year);
            if (result == null) return NotFound();

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; //  importante

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Reporte");

            ws.Cells[1, 1].Value = "País";
            ws.Cells[1, 2].Value = result.CountryName;
            ws.Cells[2, 1].Value = "Año";
            ws.Cells[2, 2].Value = result.Year;
            ws.Cells[3, 1].Value = "Tasa Retorno";
            ws.Cells[3, 2].Value = result.ReturnRate;

            ws.Cells[5, 1].Value = "Indicador";
            ws.Cells[5, 2].Value = "Valor";
            ws.Cells[5, 3].Value = "Peso";
            ws.Cells[5, 4].Value = "Más alto mejor";

            int row = 6;
            foreach (var d in result.Details)
            {
                ws.Cells[row, 1].Value = d.Indicator;
                ws.Cells[row, 2].Value = d.Value;
                ws.Cells[row, 3].Value = d.Weight;
                ws.Cells[row, 4].Value = d.HigherIsBetter ? "Sí" : "No";
                row++;
            }

            var stream = new MemoryStream(package.GetAsByteArray());
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte.xlsx");
        }*/
        


        [HttpGet]
        public async Task<IActionResult> ExportPdf(int countryId, int year)
        {
            var result = await _simulationService.GetDetailedSimulationAsync(countryId, year);
            if (result == null) return NotFound();

            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community; //  añade esto

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text("Reporte de Simulación").FontSize(20).Bold();

                    page.Content().Column(col =>
                    {
                        col.Item().Text($"País: {result.CountryName}");
                        col.Item().Text($"Año: {result.Year}");
                        col.Item().Text($"Tasa de Retorno: {result.ReturnRate:F2}%");

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(150);
                                c.ConstantColumn(80);
                                c.ConstantColumn(60);
                                c.ConstantColumn(100);
                            });

                            table.Header(h =>
                            {
                                h.Cell().Text("Indicador").Bold();
                                h.Cell().Text("Valor").Bold();
                                h.Cell().Text("Peso").Bold();
                                h.Cell().Text("Más alto mejor").Bold();
                            });

                            foreach (var d in result.Details)
                            {
                                table.Cell().Text(d.Indicator);
                                table.Cell().Text(d.Value.ToString());
                                table.Cell().Text(d.Weight.ToString());
                                table.Cell().Text(d.HigherIsBetter ? "Sí" : "No");
                            }
                        });
                    });
                });
            });

            var stream = new MemoryStream();
            pdf.GeneratePdf(stream);
            stream.Position = 0;

            return File(stream, "application/pdf", "Reporte.pdf");
        }

       

    }
}

