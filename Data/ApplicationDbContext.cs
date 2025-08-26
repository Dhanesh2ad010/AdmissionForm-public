using AdmissionForm.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AdmissionForm.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // Keeps Identity setup intact

        // 👇 Paste this snippet here
        modelBuilder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(string))
            .ToList()
            .ForEach(p => p.SetColumnType("varchar(255)"));
        modelBuilder.Entity<Roles>().HasData(new Roles
        {
            ID = 1,
            Name = "Admin",

        });


        // Sample Department
        modelBuilder.Entity<Departments>().HasData(new Departments
        {
            ID = 1,
            Name = "Administration",
            Code = "ADM"
        });
        modelBuilder.Entity<SchoolDetails>()
            .HasOne(sd => sd.SSLCDetails)
            .WithOne(ss => ss.SchoolDetails)
            .HasForeignKey<SchoolDetails>(sd => sd.SSLCDetailsId);
        modelBuilder.Entity<SchoolDetails>()
            .HasOne(sd => sd.HSCDetails)
            .WithOne(hsc => hsc.SchoolDetails)
            .HasForeignKey<SchoolDetails>(sd => sd.HSCDetailsId);
        modelBuilder.Entity<AdmissionRecords>()
        .HasOne(ar => ar.PersonalDetails)
        .WithOne(pd => pd.AdmissionRecords)
        .HasForeignKey<AdmissionRecords>(ar => ar.PersonalDetailsId);

        modelBuilder.Entity<AdmissionRecords>()
            .HasOne(ar => ar.AcademicDetails)
            .WithOne(ad => ad.AdmissionRecords)
            .HasForeignKey<AdmissionRecords>(ar => ar.AcademicDetailsId);

        modelBuilder.Entity<AdmissionRecords>()
            .HasOne(ar => ar.SchoolDetails)
            .WithOne(sd => sd.AdmissionRecords)
            .HasForeignKey<AdmissionRecords>(ar => ar.SchoolDetailsId);

        modelBuilder.Entity<AdmissionRecords>()
            .HasOne(ar => ar.TransportDetails)
            .WithOne(td => td.AdmissionRecords)
            .HasForeignKey<AdmissionRecords>(ar => ar.TransportDetailsId);

        // You can also configure other mappings here
    }

    public DbSet<Departments> Departments { get; set; }
    
    public DbSet<Roles> AppRoles { get; set; }
    
    public DbSet<PageGroup> PageGroups{ get; set; }
    public DbSet<AccessPoint> AccessPoints{ get; set; }
    
    public DbSet<RolePageGroup> RolePageGroups { get; set; }
    public DbSet<RoleAccessPoint> RoleAccessPoints { get; set; }
    public DbSet<PersonalDetails> PersonalDetails { get; set; }
    public DbSet<CertificatesManagement> CertificatesManagement { get; set; }
    public DbSet<MQFeesDetails> MQFeesDetails { get; set; }
    public DbSet<GQFeesDetails> GQFeesDetails { get; set; }
    public DbSet<TNEAGQSeats> TNEAGQSeats { get; set; }
    public DbSet<DiplomoDetails> DiplomoDetails { get; set; }
    public DbSet<RoundSelection> RoundSelection { get; set; }
    public DbSet<SSLCDetails> SSLCDetails { get; set; }
    public DbSet<AcademicDetails> AcademicDetails { get; set; }
    public DbSet<SchoolDetails> SchoolDetails { get; set; }
    public DbSet<HSCDetails> HSCDetails { get; set; }
    public DbSet<TransportDetails> TransportDetails { get; set; }
    public DbSet<TNEASeatMatrix> TNEASeatMatrix { get; set; }
    public DbSet<AdmissionRecords> AdmissionRecords { get; set; }
    public DbSet<SchoolData> Schools { get; set; }
    public DbSet<RoundAdmittedCategory> RoundAdmittedCategories { get; set; }
    public DbSet<SeatAllottedCategory> SeatAllottedCategories { get; set; }
    public DbSet<ScholarShip> ScholarShips { get; set; }
    public DbSet<AdmissionRound> AdmissionRounds { get; set; }



    public static class AdmissionNoGenerator
    {

    }

}