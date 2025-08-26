using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdmissionForm.Models
{
    public class Departments
    {
        [Key]
        public int ID { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        [Display(Name = "Is Academic")]
        public bool IsAcademic { get; set; } = true;
        internal static object Select(Func<object, SelectListItem> value)
        {
            throw new NotImplementedException();
        }
    }
}

