using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages_Admin_Department
{
    [AdminValidation]
    public class DetailsModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public DetailsModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Departments Departments { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departments = await _context.Departments.FirstOrDefaultAsync(m => m.ID == id);

            if (departments is not null)
            {
                Departments = departments;

                return Page();
            }

            return NotFound();
        }
    }
}
