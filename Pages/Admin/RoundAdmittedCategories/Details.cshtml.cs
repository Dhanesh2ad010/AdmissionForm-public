using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages.Admin.RoundAdmittedCategories
{
    public class DetailsModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public DetailsModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public RoundAdmittedCategory RoundAdmittedCategory { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var roundadmittedcategory = await _context.RoundAdmittedCategories.FirstOrDefaultAsync(m => m.Id == id);

            if (roundadmittedcategory is not null)
            {
                RoundAdmittedCategory = roundadmittedcategory;

                return Page();
            }

            return NotFound();
        }
    }
}
