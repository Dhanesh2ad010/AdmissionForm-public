using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages.Users.StudentPersonalDetails
{
    public class DeleteModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public DeleteModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PersonalDetails PersonalDetails { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personaldetails = await _context.PersonalDetails.FirstOrDefaultAsync(m => m.Id == id);

            if (personaldetails is not null)
            {
                PersonalDetails = personaldetails;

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

            var personaldetails = await _context.PersonalDetails.FindAsync(id);
            if (personaldetails != null)
            {
                PersonalDetails = personaldetails;
                _context.PersonalDetails.Remove(PersonalDetails);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
