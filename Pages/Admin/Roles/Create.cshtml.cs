using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AdmissionForm.Data;
using AdmissionForm.Models;

namespace AdmissionForm.Pages_Admin_Roles
{
    [AdminValidation]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Roles Role { get; set; } = new();

        // For dropdown or data validations


        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            Role.Name = Role.Name?.Trim();
            if (string.IsNullOrEmpty(Role.Name))
            {
                ModelState.AddModelError("Role.Name", "Role name is required.");
                return Page();
            }

            var exists = await Task.Run(() => _context.AppRoles.Any(r => r.Name == Role.Name));
            if (exists)
            {
                ModelState.AddModelError("Role.Name", "This role already exists.");
                return Page();
            }

            _context.AppRoles.Add(Role);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Role '{Role.Name}' created successfully.";

            return RedirectToPage("./Index");
        }
    }
}