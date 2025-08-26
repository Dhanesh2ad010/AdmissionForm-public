using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using AdmissionForm.Models;
using System.Collections.Generic;

public class SyncPagesModel : PageModel
{

    private readonly IWebHostEnvironment _env;
    private readonly ApplicationDbContext _context;
    [AdminValidation]
    public SyncPagesModel(IWebHostEnvironment env, ApplicationDbContext context)
    {
        _env = env;
        _context = context;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var userPagesRoot = Path.Combine(_env.ContentRootPath, "Pages", "Users");
        var pageFiles = Directory.GetFiles(userPagesRoot, "*.cshtml", SearchOption.AllDirectories);

        // Load all PageGroups once and cache by name
        var pageGroupCache = await _context.PageGroups
            .Include(pg => pg.AccessPoints)
            .ToDictionaryAsync(pg => pg.Name);

        foreach (var filePath in pageFiles)
        {
            var relativePath = Path.GetRelativePath(userPagesRoot, filePath).Replace("\\", "/");
            var segments = relativePath.Split('/');

            if (segments.Length < 2) continue; // Skip root-level pages

            var groupName = segments[0]; // e.g., Departments
            var actionName = Path.GetFileNameWithoutExtension(filePath); // e.g., Create
            var relativeUrl = $"/Users/{Path.ChangeExtension(relativePath, null)}";

            // Fetch from cache or create new PageGroup
            if (!pageGroupCache.TryGetValue(groupName, out var pageGroup))
            {
                pageGroup = new PageGroup
                {
                    Name = groupName,
                    AccessPoints = new List<AccessPoint>()
                };
                _context.PageGroups.Add(pageGroup);
                pageGroupCache[groupName] = pageGroup;
            }

            // Avoid duplicate AccessPoints
            if (!pageGroup.AccessPoints.Any(ap => ap.Action == actionName))
            {
                pageGroup.AccessPoints.Add(new AccessPoint
                {
                    Action = actionName,
                    Url = relativeUrl
                });
            }
        }

        await _context.SaveChangesAsync();
        TempData["Status"] = "Pages synced successfully!";
        return RedirectToPage(); // stay on the same page
    }
}