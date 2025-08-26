using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using AdmissionForm.Data;
using Microsoft.AspNetCore.Identity;
using AdmissionForm.Models;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Parameters;
public class AccessValidationAttribute : Attribute, IAsyncPageFilter
{
    private readonly string _action;
    private readonly string _group;

    public AccessValidationAttribute(string group, string action)
    {
        _group = group;
        _action = action;
    }

    public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        var serviceProvider = context.HttpContext.RequestServices;
        var logger = context.HttpContext.RequestServices.GetService<ILogger<AccessValidationAttribute>>();
        if (logger == null)
        {
            context.Result = new StatusCodeResult(500);
            return;
        }

        logger.LogInformation("Validating access for group: {Group}, action: {Action}", _group, _action);
      
        var userManager = serviceProvider.GetService<UserManager<ApplicationUser>>();
   
        var dbContext = serviceProvider.GetService<ApplicationDbContext>();


        if (userManager == null || dbContext == null)
        {
      
            context.Result = new StatusCodeResult(500); // Dependency not available
            return;
        }

        var user = await userManager.GetUserAsync(context.HttpContext.User);
        if (user == null)
        {
            context.Result = new ForbidResult();
            return;
        }
        var users = await userManager.Users
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == user.Id);
        
        if (user?.Roles == null)
        {
            context.Result = new ForbidResult();
            return;
        }
        
        // Confirm that PageGroup navigation property isn't null
        var hasAccess = await dbContext.RoleAccessPoints
            .Include(rp => rp.AccessPoint)
                .ThenInclude(ap => ap.PageGroup)
            .Include(rp => rp.Role)
            .AnyAsync(rp =>
                rp.Role.ID == user.Roles.ID &&
                rp.AccessPoint.Action == _action &&
                rp.AccessPoint.PageGroup != null &&
                rp.AccessPoint.PageGroup.Name == _group);



        if (!hasAccess && !(user.Roles is { Name: var roleName } && roleName!.Equals("Admin", StringComparison.OrdinalIgnoreCase)))

        {
            context.Result = new ForbidResult();
            return;
        }

        await next();
    }

    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context) => Task.CompletedTask;
}