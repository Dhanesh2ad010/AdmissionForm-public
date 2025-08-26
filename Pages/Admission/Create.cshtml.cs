using AdmissionForm.Data;
using AdmissionForm.Models;
using AdmissionForm.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdmissionForm.Pages_Admission
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IAdmissionSessionService _sessionService;
        private readonly QrCodeService _qrCodeService;
        private readonly IImageService _imageService;
        private readonly AdmissionNumberService _admissionNumberService;
        private readonly ITransportService _transportservice;
        public string AadhaarNumber { get; set; }
        public CreateModel(
            ApplicationDbContext context,
            IImageService imageService,
            AdmissionNumberService admissionNumberService,
            IAdmissionSessionService sessionService,
            ITransportService transportservice,
            QrCodeService qrCodeService)
        {
            _context = context;
            _imageService = imageService;
            _admissionNumberService = admissionNumberService;
            _sessionService = sessionService;
            _qrCodeService = qrCodeService;
            _transportservice = transportservice;
        }

        [BindProperty] public AdmissionRecords AdmissionRecords { get; set; } = new();
        [BindProperty] public PersonalDetails PersonalDetails { get; set; } = new();
        [BindProperty] public AcademicDetails AcademicDetails { get; set; } = new();
        [BindProperty] public SSLCDetails SSLCDetails { get; set; } = new();
        [BindProperty] public HSCDetails HSCDetails { get; set; } = new();
        [BindProperty] public SchoolDetails SchoolDetails { get; set; } = new();
        [BindProperty] public TransportDetails TransportDetails { get; set; } = new();
        [BindProperty] public DiplomoDetails DiplomoDetails { get; set; } = new();
        public IEnumerable<SelectListItem> BusRoutes { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> BusStops { get; set; } = new List<SelectListItem>();

        public string UploadPageUrl { get; private set; } = "";
        public string UploadQrBase64 { get; private set; } = "";
        public SelectListItem[]? DepartmentOptions { get; private set; }
        public SelectListItem[]? ScholarShipOptions { get; private set; }
        public SelectListItem[]? RoundAdmittedCategoryOptions { get; private set; }
        public SelectListItem[]? SeatAllottedCategoryOptions { get; private set; }
        public SelectListItem[]? AdmissionRoundOptions { get; private set; }
        public Dictionary<string, string> QrImagesBase64 { get; private set; } = new();

        #region Session Helpers
        private AdmissionSessionModel LoadSession() => _sessionService.Load();
        private void SaveSession(AdmissionSessionModel model) => _sessionService.Save(model);
        #endregion

        #region Dropdowns & QR
        private async Task LoadDropdownDataAsync(
            DistrictService districtService,
            TalukService talukService,
            SchoolRecords schoolRecords)
        {
            PersonalDetails.LoadTaluk(talukService);
            PersonalDetails.LoadDistricts(districtService);
            await SchoolDetails.LoadSchoolsAsync(schoolRecords);
            await LoadDepartmentOptionsAsync();
        }

        private async Task LoadDepartmentOptionsAsync()
        {
            DepartmentOptions = await _context.Departments
                .Where(d => d.IsAcademic)
                .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                .ToArrayAsync();
            RoundAdmittedCategoryOptions = await _context.RoundAdmittedCategories
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),  // Use Id or Code
                    Text = r.Name
                })
                .ToArrayAsync();
            ScholarShipOptions = await _context.RoundAdmittedCategories
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),  // Use Id or Code
                    Text = r.Name
                })
                .ToArrayAsync();
            SeatAllottedCategoryOptions = await _context.SeatAllottedCategories
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),  // Use Id or Code
                    Text = r.Name
                })
                .ToArrayAsync();
            AdmissionRoundOptions = await _context.AdmissionRounds
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),  // Use Id or Code
                    Text = r.Name
                })
                .ToArrayAsync();


        }
       

        private void GenerateQr(ILinkTokenService linkTokenService, string aadhaarNumber)
        {
            var token = linkTokenService.CreateUploadToken(aadhaarNumber, TimeSpan.FromMinutes(15));
            UploadPageUrl = Url.Page("UploadImages", null, new { token }, Request.Scheme);
            UploadQrBase64 = _qrCodeService.GeneratePngBase64(UploadPageUrl);
        }
        #endregion



        public async Task<IActionResult> OnGet(
            [FromServices] DistrictService districtService,
            [FromServices] TalukService talukService,
            [FromServices] SchoolRecords schoolRecords,
            [FromServices] ILinkTokenService linkTokenService,
            string aadhaar)
        {
            AadhaarNumber = aadhaar;
            string normalizedAadhaar = AadhaarNumber?.Trim();

            // Check across all admission records
            bool exists = _context.AdmissionRecords
                .Any(r => r.PersonalDetails != null &&
                          r.PersonalDetails.AadhaarNumber == normalizedAadhaar);


            if (exists)
            {

                return RedirectToPage("../Index", new { Message = $"Applicaiton with this Aadhaar Number: {AadhaarNumber} already exist" });
            }
            var session = LoadSession();

            AdmissionRecords = session.AdmissionRecords;
            PersonalDetails = session.PersonalDetails;
            AcademicDetails = session.AcademicDetails;
            SSLCDetails = session.SSLCDetails;
            HSCDetails = session.HSCDetails;
            SchoolDetails = session.SchoolDetails;
            TransportDetails = session.TransportDetails;
            session.PersonalDetails.AadhaarNumber = AadhaarNumber;
            SaveSession(session);

            GenerateQr(linkTokenService, PersonalDetails.AadhaarNumber);
            await LoadDropdownDataAsync(districtService, talukService, schoolRecords);
            BusRoutes = _transportservice.GetBusRoutes()
                         .Select(r => new SelectListItem { Value = r, Text = r });
            if (!string.IsNullOrEmpty(TransportDetails?.BusRoute))
            {
                BusStops = _transportservice.GetBusStops(TransportDetails.BusRoute)
                    .Select(s => new SelectListItem
                    {
                        Value = s,
                        Text = s,
                        Selected = (s == TransportDetails.BusStop)
                    });
            }
            return Page();
        }
        public JsonResult OnGetStops(string route)
        {

            var stops = _transportservice.GetBusStops(route)
                .Select(s => new SelectListItem { Value = s, Text = s });

            return new JsonResult(stops);
        }
        public JsonResult OnGetImagePaths()
        {
            var session = LoadSession();
            var details = session.PersonalDetails;
            var imageUrls = new
            {
                ProfilePhoto = string.IsNullOrEmpty(details?.ProfilePhotoPath) ? null : _imageService.GetImageUrl(details.ProfilePhotoPath),
                FatherPhoto = string.IsNullOrEmpty(details?.FatherProfilePhotoPath) ? null : _imageService.GetImageUrl(details.FatherProfilePhotoPath),
                MotherPhoto = string.IsNullOrEmpty(details?.MotherProfilePhotoPath) ? null : _imageService.GetImageUrl(details.MotherProfilePhotoPath),
                Signature = string.IsNullOrEmpty(details?.SignaturePath) ? null : _imageService.GetImageUrl(details.SignaturePath)
            };
            return new JsonResult(imageUrls);
        }
        public JsonResult OnGetBusDetails(string route, string stop)
        {
            var details = _transportservice.GetBusDetails(route, stop)
                .Select(d => new { busNo = d.BusNo, busTime = d.BusTime }).FirstOrDefault();

            return new JsonResult(details);
        }
        #region Step Handlers
        public IActionResult OnPostStep1()
        {

            var session = LoadSession();

            foreach (var key in ModelState.Keys.ToList())
            {

                if (!key.StartsWith("AdmissionRecords"))
                {
                    ModelState[key].Errors.Clear();
                    ModelState[key].ValidationState = ModelValidationState.Valid;
                }
            }
            var quotaValue = AdmissionRecords.Quota;

            if (quotaValue == "GOVERNMENT QUOTA")
            {
                var requiredProps = new[] { nameof(AdmissionRecords.Round), nameof(AdmissionRecords.AdmittedCategory), nameof(AdmissionRecords.AllottedCommunity) };

                foreach (var prop in requiredProps)
                {
                    var value = typeof(AdmissionRecords).GetProperty(prop)?.GetValue(AdmissionRecords)?.ToString();
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        ModelState.AddModelError($"Admission Details.{prop}", $"{prop} is required for this step.");
                    }
                }
            }
            // Check and print errors
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                .Where(m => m.Value.Errors.Count > 0)
                .Select(m => new { Key = m.Key, Errors = m.Value.Errors.Select(e => e.ErrorMessage) });

                return new JsonResult(new { success = false, errors });

            }
            session.TransportDetails = TransportDetails;

            session.AdmissionRecords = AdmissionRecords;
            SaveSession(session);
            return new JsonResult(new { success = true });
        }

        public IActionResult OnPostStep2()
        {
            var session = LoadSession();
            foreach (var key in ModelState.Keys.ToList())
            {
                if (key.StartsWith("PersonalDetails.") &&
                    !key.Contains("PermanentAddress") &&
                    !key.Contains("CommunicationAddress"))
                {
                    // Keep validation
                    continue;
                }

                // Clear errors for everything else
                ModelState[key].Errors.Clear();
                ModelState[key].ValidationState = ModelValidationState.Valid;
            }

            // Check and print errors
            if (!ModelState.IsValid)
            {

                var errors = ModelState
                .Where(m => m.Value.Errors.Count > 0)
                .Select(m => new { Key = m.Key, Errors = m.Value.Errors.Select(e => e.ErrorMessage) });

                return new JsonResult(new { success = false, errors });

            }
            session.PersonalDetails = PersonalDetails;
            SaveSession(session);
            return new JsonResult(new { success = true });
        }

        public IActionResult OnPostStep3()
        {
       
            var session = LoadSession();
            foreach (var key in ModelState.Keys.ToList())
            {

                if (!key.StartsWith("PersonalDetails.Permanent") && !key.StartsWith("PersonalDetails.Communication")) // keep only step-specific fields
                {
                    ModelState[key].Errors.Clear();
                    ModelState[key].ValidationState = ModelValidationState.Valid;
                }
            }

            // Check and print errors
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                .Where(m => m.Value.Errors.Count > 0)
                .Select(m => new { Key = m.Key, Errors = m.Value.Errors.Select(e => e.ErrorMessage) });

                return new JsonResult(new { success = false, errors });

            }

            session.PersonalDetails = PersonalDetails;
            SaveSession(session);
            return new JsonResult(new { success = true });
        }

        public IActionResult OnPostStep4()
        {
            var session = LoadSession();
            foreach (var key in ModelState.Keys.ToList())
            {

                if (!key.StartsWith("SchoolDetails")) // keep only step-specific fields
                {
                    ModelState[key].Errors.Clear();
                    ModelState[key].ValidationState = ModelValidationState.Valid;
                }
            }

            // Check and print errors
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                .Where(m => m.Value.Errors.Count > 0)
                .Select(m => new { Key = m.Key, Errors = m.Value.Errors.Select(e => e.ErrorMessage) });

                return new JsonResult(new { success = false, errors });

            }
            SchoolDetails.SSLCDetails = SSLCDetails;
            SchoolDetails.HSCDetails = HSCDetails;
            SchoolDetails.DiplomoDetails = DiplomoDetails;
            session.SchoolDetails = SchoolDetails;
            SaveSession(session);
            return new JsonResult(new { success = true });
        }
        #endregion

        public async Task<IActionResult> OnPostAsync(
            [FromServices] DistrictService districtService,
            [FromServices] TalukService talukService,
            [FromServices] SchoolRecords schoolRecords,
            [FromServices] ILinkTokenService linkTokenService)
        {
            var session = LoadSession();

            // Persist uploaded paths from session
            PersonalDetails.ProfilePhotoPath = session.PersonalDetails.ProfilePhotoPath;
            PersonalDetails.MotherProfilePhotoPath = session.PersonalDetails.MotherProfilePhotoPath;
            PersonalDetails.FatherProfilePhotoPath = session.PersonalDetails.FatherProfilePhotoPath;
            PersonalDetails.SignaturePath = session.PersonalDetails.SignaturePath;

            session.AcademicDetails = AcademicDetails;
            SaveSession(session);

            if (!ModelState.IsValid)
            {

                foreach (var entry in ModelState.SelectMany(e => e.Value.Errors))
                    Console.WriteLine($"ModelState Error: {entry.ErrorMessage}");

                GenerateQr(linkTokenService, PersonalDetails.AadhaarNumber);
                await LoadDropdownDataAsync(districtService, talukService, schoolRecords);
                return Page();
            }

            try
            {
                // Check if Aadhaar already exists
                var existingRecord = await _context.AdmissionRecords
                    .Include(r => r.PersonalDetails)
                    .Include(r => r.AcademicDetails)
                    .Include(r => r.SchoolDetails)
                    .Include(r => r.TransportDetails)
                    .FirstOrDefaultAsync(r => r.PersonalDetails.AadhaarNumber == session.PersonalDetails.AadhaarNumber);

                if (existingRecord != null)
                {
                    // ? Update existing record
                    existingRecord.PersonalDetails = session.PersonalDetails;
                    existingRecord.AcademicDetails = session.AcademicDetails;
                    existingRecord.SchoolDetails = session.SchoolDetails;

                   
                    existingRecord.TransportDetails = session.TransportDetails;

                    // Keep existing admission number (dont generate new one)
                    _context.AdmissionRecords.Update(existingRecord);
                }
                else
                {
                    // ? Create new record
                    SchoolDetails.SSLCDetails = session.SchoolDetails.SSLCDetails;
                    SchoolDetails.HSCDetails = session.SchoolDetails.HSCDetails;
                    if (!string.IsNullOrEmpty(TransportDetails?.BusNo))
                        SchoolDetails.DiplomoDetails = session.SchoolDetails.DiplomoDetails;

                    AdmissionRecords.PersonalDetails = session.PersonalDetails;
                    AdmissionRecords.AcademicDetails = session.AcademicDetails;
                    AdmissionRecords.SchoolDetails = session.SchoolDetails;

                    if (!string.IsNullOrEmpty(TransportDetails?.BusNo))
                        AdmissionRecords.TransportDetails = TransportDetails;

                    AdmissionRecords.AdmissionNo = await _admissionNumberService.GenerateAsync();

                    _context.AdmissionRecords.Add(AdmissionRecords);
                }

                await _context.SaveChangesAsync();
                _sessionService.Clear();

                return RedirectToPage("/Index" );
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"DB Save Error: {ex.Message}");
                ModelState.AddModelError("", "An error occurred while saving the data. Please try again.");
                await LoadDropdownDataAsync(districtService, talukService, schoolRecords);
                return Page();
            }

        }

        public class AdmissionSessionModel
        {
            public AdmissionRecords AdmissionRecords { get; set; } = new();
            public PersonalDetails PersonalDetails { get; set; } = new();
            public AcademicDetails AcademicDetails { get; set; } = new();
            public SSLCDetails SSLCDetails { get; set; } = new();
            public HSCDetails HSCDetails { get; set; } = new();
            public SchoolDetails SchoolDetails { get; set; } = new();
            public TransportDetails TransportDetails { get; set; } = new();
            public DiplomoDetails DiplomoDetails { get; set; } = new();
        }
    }
}