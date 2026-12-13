
using DWCC_Document_System.Models;
using Microsoft.EntityFrameworkCore;

namespace DWCC_Document_System.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<StudentProfile> Students => Set<StudentProfile>();
    public DbSet<DocumentType> DocumentTypes => Set<DocumentType>();
    public DbSet<DocumentRequest> DocumentRequests => Set<DocumentRequest>();
    public DbSet<StatusHistory> StatusHistory => Set<StatusHistory>();
    public DbSet<ReleaseRecord> ReleaseRecords => Set<ReleaseRecord>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);

        // Explicitly define primary keys
        model.Entity<AppUser>().HasKey(x => x.UserId);
        model.Entity<StudentProfile>().HasKey(x => x.StudentId);
        model.Entity<DocumentType>().HasKey(x => x.DocumentTypeId);
        model.Entity<DocumentRequest>().HasKey(x => x.RequestId);
        model.Entity<StatusHistory>().HasKey(x => x.HistoryId);
        model.Entity<ReleaseRecord>().HasKey(x => x.ReleaseId);

        // Unique fields
        model.Entity<AppUser>()
            .HasIndex(x => x.Email)
            .IsUnique();

        model.Entity<StudentProfile>()
            .HasIndex(x => x.StudentNumber)
            .IsUnique();

        // Relationships
        model.Entity<StudentProfile>()
            .HasOne(x => x.User)
            .WithOne(x => x.Student)
            .HasForeignKey<StudentProfile>(x => x.UserId);

        model.Entity<DocumentRequest>()
            .HasOne(x => x.Student)
            .WithMany(x => x.Requests)
            .HasForeignKey(x => x.StudentId);

        model.Entity<DocumentRequest>()
            .HasOne(x => x.DocumentType)
            .WithMany(x => x.Requests)
            .HasForeignKey(x => x.DocumentTypeId);

        model.Entity<StatusHistory>()
            .HasOne(x => x.Request)
            .WithMany(x => x.History)
            .HasForeignKey(x => x.RequestId);

        model.Entity<StatusHistory>()
            .HasOne(x => x.UpdatedByUser)
            .WithMany()
            .HasForeignKey(x => x.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<ReleaseRecord>()
            .HasOne(x => x.Request)
            .WithOne(x => x.ReleaseRecord)
            .HasForeignKey<ReleaseRecord>(x => x.RequestId);

        model.Entity<ReleaseRecord>()
            .HasOne(x => x.ReleasedByUser)
            .WithMany()
            .HasForeignKey(x => x.ReleasedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Decimal fields
        model.Entity<DocumentType>()
            .Property(x => x.Fee)
            .HasPrecision(10, 2);

        model.Entity<DocumentRequest>()
            .Property(x => x.TotalAmount)
            .HasPrecision(10, 2);
    }
}
