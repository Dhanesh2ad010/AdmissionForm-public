using AdmissionForm.Data;
using AdmissionForm.Models;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace AdmissionForm.Pages.Admission
{

    public class GeneratePdfModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IConverter _converter;
        private readonly IRazorViewEngine _viewEngine;
        private readonly ITempDataProvider _tempDataProvider;
        private readonly IServiceProvider _serviceProvider;

        public GeneratePdfModel(
            ApplicationDbContext context,
            IConverter converter,
            IRazorViewEngine viewEngine,
            ITempDataProvider tempDataProvider,
            IServiceProvider serviceProvider)
        {
            _context = context;
            _converter = converter;
            _viewEngine = viewEngine;
            _tempDataProvider = tempDataProvider;
            _serviceProvider = serviceProvider;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var record = await _context.AdmissionRecords
                .Include(a => a.PersonalDetails)
                .Include(a => a.AcademicDetails)
                .Include(a => a.SchoolDetails)
                    .ThenInclude(s => s.SSLCDetails)
                .Include(a => a.SchoolDetails)
                    .ThenInclude(s => s.HSCDetails)
                .Include(a => a.TransportDetails)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (record == null)
            {
                return NotFound();
            }

            string html = await RazorToStringRenderer.RenderViewToStringAsync(
                _viewEngine, _tempDataProvider, _serviceProvider,
                "_AdmissionRecordPdf", record);

            var globalSettings = new GlobalSettings
            {
                PaperSize = PaperKind.A4,
                Orientation = Orientation.Portrait,
                DocumentTitle = "Admission Record",
                Margins = new MarginSettings { Top = 10, Bottom = 10 }
            };

            var objectSettings = new ObjectSettings
            {
                HtmlContent = html,
                WebSettings = { DefaultEncoding = "utf-8" }
            };

            var pdf = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            byte[] pdfBytes = _converter.Convert(pdf);
            return new FileContentResult(pdfBytes, "application/pdf")
            {
                FileDownloadName = $"AdmissionRecord_{record.AdmissionNo}.pdf"
            };
        }
    }
    public static class RazorToStringRenderer
    {
        public static async Task<string> RenderViewToStringAsync(
            IRazorViewEngine viewEngine,
            ITempDataProvider tempDataProvider,
            IServiceProvider serviceProvider,
            string viewName,
            object model)
        {
            var actionContext = new ActionContext(
                new DefaultHttpContext { RequestServices = serviceProvider },
                new Microsoft.AspNetCore.Routing.RouteData(),
                new PageActionDescriptor());

            using var sw = new StringWriter();
            var viewResult = viewEngine.FindView(actionContext, viewName, false);

            if (viewResult.View == null)
                throw new ArgumentNullException($"{viewName} not found");

            var viewDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            {
                Model = model
            };

            var viewContext = new ViewContext(
                actionContext, viewResult.View, viewDictionary,
                new TempDataDictionary(actionContext.HttpContext, tempDataProvider),
                sw, new HtmlHelperOptions());

            await viewResult.View.RenderAsync(viewContext);
            return sw.ToString();
        }
    }
}