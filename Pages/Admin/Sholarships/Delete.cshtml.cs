using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages.Admin.Sholarships
{
    public class DeleteModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public DeleteModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ScholarShip ScholarShip { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var scholarship = await _context.ScholarShips.FirstOrDefaultAsync(m => m.Id == id);

            if (scholarship is not null)
            {
                ScholarShip = scholarship;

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

            var scholarship = await _context.ScholarShips.FindAsync(id);
            if (scholarship != null)
            {
                ScholarShip = scholarship;
                _context.ScholarShips.Remove(ScholarShip);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
