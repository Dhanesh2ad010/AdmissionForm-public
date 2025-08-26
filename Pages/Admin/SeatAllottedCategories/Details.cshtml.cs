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
    public class DetailsModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public DetailsModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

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
    }
}
