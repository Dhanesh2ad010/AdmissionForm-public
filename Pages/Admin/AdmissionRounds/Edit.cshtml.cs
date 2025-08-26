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

namespace AdmissionForm.Pages.Admin.AdmissionRounds
{
    public class EditModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public EditModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public AdmissionRound AdmissionRound { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var admissionround =  await _context.AdmissionRounds.FirstOrDefaultAsync(m => m.Id == id);
            if (admissionround == null)
            {
                return NotFound();
            }
            AdmissionRound = admissionround;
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

            _context.Attach(AdmissionRound).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AdmissionRoundExists(AdmissionRound.Id))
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

        private bool AdmissionRoundExists(int id)
        {
            return _context.AdmissionRounds.Any(e => e.Id == id);
        }
    }
}
