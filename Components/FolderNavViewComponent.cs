using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions;
namespace AdmissionForm.Components
{
    public class FolderNavViewComponent : ViewComponent
    {
        public class FolderDisplayModel
        {
            public string OriginalName { get; set; }      // e.g. "UserRoles"
            public string DisplayName { get; set; }       // e.g. "User Roles"
        }
        public IViewComponentResult Invoke()
        {
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Pages", "Admin");



            var folders = Directory.Exists(folderPath)
             ? Directory.GetDirectories(folderPath)
                 .Select(Path.GetFileName)
                 .Where(name => !string.Equals(name, "Sync", StringComparison.OrdinalIgnoreCase))
                 .Select(name => new FolderDisplayModel
                 {
                     OriginalName = name,
                     DisplayName = Regex.Replace(name, "(?<!^)([A-Z])", " $1")
                 })
                 .ToList()
             : new List<FolderDisplayModel>();

                    return View(folders);

        }
    }
}
