using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages_Admin_Users
{
    [AdminValidation]
    public class DetailsModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public DetailsModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public ApplicationUser ApplicationUser { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var applicationuser = await _context.Users.FirstOrDefaultAsync(m => m.Id == id);

            if (applicationuser is not null)
            {
                ApplicationUser = applicationuser;

                return Page();
            }

            return NotFound();
        }
    }
}
