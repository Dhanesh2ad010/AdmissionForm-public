using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages.Admin.SeatAllottedCategories
{
    public class DeleteModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public DeleteModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public SeatAllottedCategory SeatAllottedCategory { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seatallottedcategory = await _context.SeatAllottedCategories.FirstOrDefaultAsync(m => m.Id == id);

            if (seatallottedcategory is not null)
            {
                SeatAllottedCategory = seatallottedcategory;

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

            var seatallottedcategory = await _context.SeatAllottedCategories.FindAsync(id);
            if (seatallottedcategory != null)
            {
                SeatAllottedCategory = seatallottedcategory;
                _context.SeatAllottedCategories.Remove(SeatAllottedCategory);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
