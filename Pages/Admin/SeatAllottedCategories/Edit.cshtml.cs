using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages.Admin.SeatAllottedCategories
{
    public class EditModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public EditModel(AdmissionForm.Data.ApplicationDbContext context)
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

            var seatallottedcategory =  await _context.SeatAllottedCategories.FirstOrDefaultAsync(m => m.Id == id);
            if (seatallottedcategory == null)
            {
                return NotFound();
            }
            SeatAllottedCategory = seatallottedcategory;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(SeatAllottedCategory).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SeatAllottedCategoryExists(SeatAllottedCategory.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool SeatAllottedCategoryExists(int id)
        {
            return _context.SeatAllottedCategories.Any(e => e.Id == id);
        }
    }
}
