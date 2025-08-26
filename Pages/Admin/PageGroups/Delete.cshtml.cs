using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages_Admin_PageGroups
{
    [AdminValidation]
    public class DeleteModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public DeleteModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PageGroup PageGroup { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pagegroup = await _context.PageGroups.FirstOrDefaultAsync(m => m.ID == id);

            if (pagegroup is not null)
            {
                PageGroup = pagegroup;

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

            var pagegroup = await _context.PageGroups.FindAsync(id);
            if (pagegroup != null)
            {
                PageGroup = pagegroup;
                _context.PageGroups.Remove(PageGroup);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
