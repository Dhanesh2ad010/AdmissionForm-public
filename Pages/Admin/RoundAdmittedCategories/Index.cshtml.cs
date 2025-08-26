using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages.Admin.RoundAdmittedCategories
{
    public class IndexModel : PageModel
    {
        private readonly AdmissionForm.Data.ApplicationDbContext _context;

        public IndexModel(AdmissionForm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<RoundAdmittedCategory> RoundAdmittedCategory { get;set; } = default!;

        public async Task OnGetAsync()
        {
            RoundAdmittedCategory = await _context.RoundAdmittedCategories.ToListAsync();
        }
    }
}
