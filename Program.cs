using AdmissionForm.Areas.Identity.Data;
using AdmissionForm.Data;
using AdmissionForm.Models;
using AdmissionForm.Services;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.StaticWebAssets;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using System.Runtime.Loader;
using System.Security.Claims;



var builder = WebApplication.CreateBuilder(args);

var env = builder.Environment;

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString,ServerVersion.AutoDetect(connectionString)));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddSingleton<IEmailSender, EmailSender>();
builder.Logging.ClearProviders();
builder.Logging.AddConsole(); // Enables output in the terminal
builder.Logging.SetMinimumLevel(LogLevel.Debug);
//builder.Services.AddTransient<SchoolSeeder>();


builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
}).AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddScoped<AccessService>();
builder.Services.AddScoped<AdminService>();
builder.Services.AddScoped<DistrictService>();
builder.Services.AddScoped<TalukService>();
builder.Services.AddScoped<SchoolRecords>();
builder.Services.AddHttpContextAccessor();
builder.Services.Configure<IdentityOptions>(options =>
{
    options.User.RequireUniqueEmail = true;
});
builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<QrCodeService>();
builder.Services.AddScoped<IAdmissionSessionService, AdmissionSessionService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AdmissionNumberService>();
builder.Services.AddSingleton<ITransportService, TransportService>();
builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache(); // Required for storing session data in memory
builder.Services.AddDataProtection();

builder.Services.AddSingleton<ILinkTokenService, LinkTokenService>();

var context = new CustomAssemblyLoadContext();
var dllPath = Path.Combine(env.ContentRootPath, "libwkhtmltox", "libwkhtmltox.dll");
context.LoadUnmanagedLibrary(dllPath);

builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
builder.Services.AddScoped<IViewRenderService, ViewRenderService>();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(220); // Optional: session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


// builder.Services.AddSingleton<IEmailSender, EmailSender>();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    //var seeder = services.GetRequiredService<SchoolSeeder>();
    //await seeder.SeedFromExcelAsync(); // <-- this triggers the Excel import
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.UseHttpsRedirection();

app.UseRouting();
app.UseSession();

app.UseAuthorization();
app.UseStaticFiles();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
await Seeder.SeedAdminUserAsync(app.Services);
app.Run();

public static class Seeder
{

    public static async Task SeedAdminUserAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var adminExists = await userManager.FindByEmailAsync("admin@example.com");
        if (adminExists == null)
        {
            var role = await dbContext.AppRoles.FindAsync(1); // Admin role
            var dept = await dbContext.Departments.FindAsync(1); // Admissions dept
            
            var adminUser = new ApplicationUser
            {
                UserName = "admin@example.com",
                Email = "admin@example.com",
                EmployeeID = "EMP001",
                Roles = role,
          
                Departments = dept,
                
                Is_active = true,
                EmailConfirmed = true
            };

            await userManager.CreateAsync(adminUser, "Admin@123"); // Set your default password here
            await userManager.AddClaimAsync(adminUser, new Claim("EmployeeID", adminUser.EmployeeID));
            await userManager.AddClaimAsync(adminUser, new Claim("Department", adminUser.Departments.Name));
            await userManager.AddClaimAsync(adminUser, new Claim("Role", adminUser.Roles.Name));
        }
    }
}
public class SchoolSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public SchoolSeeder(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task SeedFromExcelAsync()
    {
        var path = Path.Combine(_env.WebRootPath, "data", "SchoolName.xlsx");
        if (!File.Exists(path)) return;

        using var workbook = new XLWorkbook(path);
        var worksheet = workbook.Worksheet(1);
        var rows = worksheet.RangeUsed()?.RowsUsed();
        if (rows == null) return;

        foreach (var row in rows.Skip(1))
        {
            var name = row.Cell(1).GetString().Trim();
            if (!string.IsNullOrEmpty(name) &&
                !await _context.Schools.AnyAsync(s => s.Name == name))
            {
                _context.Schools.Add(new SchoolData { Name = name });
            }
        }

        await _context.SaveChangesAsync();
    }
}



public class CustomAssemblyLoadContext : AssemblyLoadContext
{
    public IntPtr LoadUnmanagedLibrary(string absolutePath)
    {
        return LoadUnmanagedDll(absolutePath);
    }

    protected override IntPtr LoadUnmanagedDll(string unmanagedDllPath)
    {
        return LoadUnmanagedDllFromPath(unmanagedDllPath);
    }

    protected override System.Reflection.Assembly Load(System.Reflection.AssemblyName assemblyName)
    {
        return null;
    }
}