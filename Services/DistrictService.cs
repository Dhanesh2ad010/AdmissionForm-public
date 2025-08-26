using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc.Rendering;

public class DistrictService
{
    private readonly string _filePath;

    public DistrictService(IWebHostEnvironment env)
    {
        _filePath = Path.Combine(env.WebRootPath, "data", "Districts.xlsx");
    }

    public List<SelectListItem> GetDistricts()
    {
        var districts = new List<SelectListItem>();

        using var workbook = new XLWorkbook(_filePath);
        var worksheet = workbook.Worksheet(1); // First worksheet

        var rows = worksheet.RangeUsed()?.RowsUsed();
        if (rows == null) return districts;

        foreach (var row in rows.Skip(1)) // Skip header row
        {
            var name = row.Cell(1).GetString().Trim();
            if (!string.IsNullOrEmpty(name))
            {
                districts.Add(new SelectListItem { Value = name, Text = name });
            }
        }

        return districts;
    }
}