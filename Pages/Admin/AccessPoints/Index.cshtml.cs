using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages_Admin_AccessPoints
{
    [AdminValidation]
    public class IndexModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public IndexModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<AccessPoint> AccessPoint { get; set; } = default!;

        public async Task OnGetAsync()
        {
            AccessPoint = await _context.AccessPoints
                .Include(a => a.PageGroup).ToListAsync();
        }
    }
}
