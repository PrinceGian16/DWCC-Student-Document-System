using DWCC_Document_System.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace DWCC_Document_System.Data;
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var hasher = services.GetRequiredService<IPasswordHasher<AppUser>>();
        if (!await db.DocumentTypes.AnyAsync())
        {
            db.DocumentTypes.AddRange(
                new DocumentType { DocumentName="Certificate of Enrollment", Description="Proof of current enrollment", Fee=50 },
                new DocumentType { DocumentName="Certificate of Grades", Description="Certified grades record", Fee=50 },
                new DocumentType { DocumentName="Transcript of Records", Description="Official academic record", Fee=50 },
                new DocumentType { DocumentName="Certificate of Good Moral Character", Description="Good moral certification", Fee=50 },
                new DocumentType { DocumentName="Diploma", Description="Graduation diploma copy", Fee=50 },
                new DocumentType { DocumentName="Other Available Documents", Description="Other documents subject to office approval", Fee=50 });
        }
        if (!await db.Users.AnyAsync())
        {
            var admin = new AppUser { FullName="System Administrator", Email="admin@dwcc.edu.ph", Role="Administrator" };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");
            var staff = new AppUser { FullName="DWCC Personnel", Email="personnel@dwcc.edu.ph", Role="Personnel" };
            staff.PasswordHash = hasher.HashPassword(staff, "Staff123!");
            var student = new AppUser { FullName="Demo Student", Email="student@dwcc.edu.ph", Role="Student" };
            student.PasswordHash = hasher.HashPassword(student, "Student123!");
            db.Users.AddRange(admin, staff, student);
            await db.SaveChangesAsync();
            db.Students.Add(new StudentProfile { UserId=student.UserId, StudentNumber="2026-00001", Program="BS Information Technology", YearLevel="1st Year" });
        }
        await db.SaveChangesAsync();
    }
}
