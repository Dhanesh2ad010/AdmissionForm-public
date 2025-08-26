using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages.Admin.SeatAllottedCategories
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
        public SeatAllottedCategory SeatAllottedCategory { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.SeatAllottedCategories.Add(SeatAllottedCategory);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
