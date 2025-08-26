using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using AdmissionForm.Data;
using Microsoft.AspNetCore.Identity;
using AdmissionForm.Models;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Parameters;
public class AdminValidation : Attribute, IAsyncPageFilter
{
    public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        var serviceProvider = context.HttpContext.RequestServices;
        var logger = serviceProvider.GetService<ILogger<AdminValidation>>();

        logger?.LogInformation("Validating admin access...");

        var userManager = serviceProvider.GetService<UserManager<ApplicationUser>>();
        var dbContext = serviceProvider.GetService<ApplicationDbContext>();

        if (userManager == null || dbContext == null)
        {
            context.Result = new StatusCodeResult(500);
            return;
        }

        var user = await userManager.GetUserAsync(context.HttpContext.User);
        if (user == null)
        {
            context.Result = new ForbidResult();
            return;
        }

        var userWithRole = await userManager.Users
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == user.Id);

        if (userWithRole?.Roles?.Name?.Equals("Admin", StringComparison.OrdinalIgnoreCase) != true)
        {
            context.Result = new ForbidResult();
            return;
        }

        await next();
    }

    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context) => Task.CompletedTask;
}