using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages.Admin.AdmissionRounds
{
    public class DetailsModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public DetailsModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public AdmissionRound AdmissionRound { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var admissionround = await _context.AdmissionRounds.FirstOrDefaultAsync(m => m.Id == id);

            if (admissionround is not null)
            {
                AdmissionRound = admissionround;

                return Page();
            }

            return NotFound();
        }
    }
}
