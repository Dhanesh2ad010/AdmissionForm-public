using Microsoft.EntityFrameworkCore;
using AdmissionForm.Data;
using System.Text.RegularExpressions;

public class AdminService
{
    private readonly ApplicationDbContext _db;

    public AdminService(ApplicationDbContext db)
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
    public async Task<bool> HasAccessToPageAsync(int roleId, string pagePath)
    {
        // Allow all access for Admin role
        if (IsAdminRole(roleId))
            return true;

        string action = ConvertPagePathToAction(pagePath);
        return await HasAccessAsync(roleId, action);
    }

    public async Task<bool> HasAccessAsync(int roleId, string action)
    {
        return await _db.RoleAccessPoints
                        .AnyAsync(r => r.RoleId == roleId && r.AccessPoint.Action == action);
    }
    private bool IsAdminRole(int roleId)
    {
        return roleId == 1; // Adjust '1' based on your actual Admin RoleId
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