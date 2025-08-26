using AdmissionForm.Data;
using Microsoft.EntityFrameworkCore;

namespace AdmissionForm.Services
{

    public class AdmissionNumberService
    {
        private readonly ApplicationDbContext _context;

        // You can change this month if your academic year starts at a different time
        private readonly int _academicYearStartMonth = 6; // June

        public AdmissionNumberService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateAsync()
        {
            // Determine academic year based on start month
            var currentYear = DateTime.Now.Year;
            var nextYear = currentYear + 1;

            if (DateTime.Now.Month < _academicYearStartMonth)
            {
                currentYear -= 1;
                nextYear = currentYear + 1;
            }

            string yearFormat = $"{currentYear}-{nextYear}";

            // Find last admission number for this academic year
            var lastRecord = await _context.AdmissionRecords
                .Where(a => a.AdmissionNo.StartsWith(yearFormat))
                .OrderByDescending(a => a.Id)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (lastRecord != null)
            {
                var lastNumberPart = lastRecord?.AdmissionNo?.Split('/').Last();
                if (int.TryParse(lastNumberPart, out int lastNum))
                {
                    nextNumber = lastNum + 1;
                }
            }

            return $"{yearFormat}/{nextNumber:D4}";
        }
    }

}

