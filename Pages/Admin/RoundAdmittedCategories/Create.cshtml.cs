using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages.Admin.RoundAdmittedCategories
{
    public class CreateModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public CreateModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public RoundAdmittedCategory RoundAdmittedCategory { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.RoundAdmittedCategories.Add(RoundAdmittedCategory);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
