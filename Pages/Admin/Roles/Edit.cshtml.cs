using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages_Admin_Roles
{
    [AdminValidation]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public EditModel(ApplicationDbContext db)
        {
            _db = db;
        }

        [BindProperty] public Roles? Role { get; set; }
        [BindProperty] public List<int> SelectedPageGroupIDs { get; set; } = new();
        [BindProperty] public List<int> SelectedAccessPointIDs { get; set; } = new();

        public List<PageGroup> PageGroups { get; set; } = new();
        public List<AccessPoint> AccessPoints { get; set; } = new();
        public Dictionary<int, List<AccessPoint>> GroupedAccessPoints { get; set; } = new();

        public List<int> AssignedPageGroupIDs { get; set; } = new();
        public List<int> AssignedAccessPointIDs { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Role = await _db.AppRoles
                            .Include(r => r.RolePageGroups)
                            .Include(r => r.RoleAccessPoints)
                            .FirstOrDefaultAsync(r => r.ID == id);

            if (Role == null) return NotFound();

            PageGroups = await _db.PageGroups.ToListAsync();
            AccessPoints = await _db.AccessPoints.ToListAsync();

            // Organize AccessPoints by their PageGroupId
            GroupedAccessPoints = AccessPoints
                .Where(a => a.PageGroupID != 0)
                .GroupBy(a => a.PageGroupID)
                .ToDictionary(g => g.Key, g => g.ToList());

            AssignedPageGroupIDs = Role.RolePageGroups.Select(rpg => rpg.PageGroupId).ToList();
            AssignedAccessPointIDs = Role.RoleAccessPoints.Select(rap => rap.AccessPointId).ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Role == null) return BadRequest();

            var roleInDb = await _db.AppRoles
                                    .Include(r => r.RolePageGroups)
                                    .Include(r => r.RoleAccessPoints)
                                    .FirstOrDefaultAsync(r => r.ID == Role.ID);

            if (roleInDb == null) return NotFound();

            roleInDb.Name = Role.Name;

            roleInDb.RolePageGroups.Clear();
            foreach (var groupId in SelectedPageGroupIDs)
            {
                roleInDb.RolePageGroups.Add(new RolePageGroup
                {
                    RoleId = Role.ID,
                    PageGroupId = groupId
                });
            }

            roleInDb.RoleAccessPoints.Clear();
            foreach (var accessId in SelectedAccessPointIDs)
            {
                roleInDb.RoleAccessPoints.Add(new RoleAccessPoint
                {
                    RoleId = Role.ID,
                    AccessPointId = accessId
                });
            }

            await _db.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}