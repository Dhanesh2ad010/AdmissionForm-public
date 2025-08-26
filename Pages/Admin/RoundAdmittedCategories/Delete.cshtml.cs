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
    public class DeleteModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public DeleteModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var roundadmittedcategory = await _context.RoundAdmittedCategories.FindAsync(id);
            if (roundadmittedcategory != null)
            {
                RoundAdmittedCategory = roundadmittedcategory;
                _context.RoundAdmittedCategories.Remove(RoundAdmittedCategory);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
