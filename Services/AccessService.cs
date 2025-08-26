using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using System.Text.RegularExpressions;

public class AccessService
{
    private readonly ApplicationDbContext _db;

    public AccessService(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Returns all permitted AccessPoint.Action strings for the given role.
    /// </summary>
    public async Task<List<string>> GetPermittedActionsAsync(int roleId)
    {
        return await _db.RoleAccessPoints
                        .Where(r => r.RoleId == roleId)
                        .Select(r => r.AccessPoint.Action)
                        .ToListAsync();
    }

    /// <summary>
    /// Checks if a role has access to a specific action.
    /// </summary>
    public async Task<bool> HasAccessAsync(int roleId, string action)
    {
        return await _db.RoleAccessPoints
                        .AnyAsync(r => r.RoleId == roleId && r.AccessPoint.Action == action);
    }

    /// <summary>
    /// Checks if a role has access to a Razor Page by path.
    /// Example pagePath: "/Admin/Roles/Details"
    /// </summary>
    public async Task<bool> HasAccessToPageAsync(int roleId, string pagePath)
    {
        string action = ConvertPagePathToAction(pagePath);
        return await HasAccessAsync(roleId, action);
    }

    /// <summary>
    /// Converts a Razor Page path to a standardized AccessPoint.Action string.
    /// </summary>
    private string ConvertPagePathToAction(string pagePath)
    {
        // Example: "/Admin/Roles/Details" ➝ "ViewAdminRolesDetails"
        string trimmedPath = pagePath.Trim('/');

        // Replace '/' with '' and prepend "View"
        string standardized = "View" + Regex.Replace(trimmedPath, @"[^\w]", "");
        return standardized;
    }
}