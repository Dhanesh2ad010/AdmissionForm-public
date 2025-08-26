using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc.Rendering;


    public class TalukService
    {
        private readonly string _filePath;

        public TalukService(IWebHostEnvironment env)
        {
            _filePath = Path.Combine(env.WebRootPath, "data", "Taluk.xlsx");
        }

        public List<SelectListItem> GetTaluk()
        {
            var taluk = new List<SelectListItem>();

            using var workbook = new XLWorkbook(_filePath);
            var worksheet = workbook.Worksheet(1); // First worksheet

            var rows = worksheet.RangeUsed()?.RowsUsed();
            if (rows == null) return taluk;

            foreach (var row in rows.Skip(1)) // Skip header row
            {
                var name = row.Cell(1).GetString().Trim();
                if (!string.IsNullOrEmpty(name))
                {
                    taluk.Add(new SelectListItem { Value = name, Text = name });
                }
            }

            return taluk;
        }
    }

