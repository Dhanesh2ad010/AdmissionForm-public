using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data; // Adjust namespace as needed
using AdmissionForm.Models; // If School model is elsewhere

namespace AdmissionForm.Services
{
    public class SchoolRecords
    {
        private readonly ApplicationDbContext _context;

        public SchoolRecords(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<SelectListItem>> GetSchoolAsync()
        {
            return await _context.Schools
                .OrderBy(s => s.Name)
                .Select(s => new SelectListItem
                {
                    Value = s.Name,
                    Text = s.Name
                })
                .ToListAsync();
        }
    }
}