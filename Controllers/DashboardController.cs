using System.Security.Claims;
using DWCC_Document_System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DWCC_Document_System.Controllers;
[Authorize]
public class DashboardController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (User.IsInRole("Student"))
        {
            var student = await db.Students.FirstOrDefaultAsync(x => x.UserId == id);
            if (student == null) return View("Student", new DashboardData());
            var requests = db.DocumentRequests.Where(x => x.StudentId == student.StudentId);
            return View("Student", new DashboardData { Total=requests.Count(), Pending=await requests.CountAsync(x=>x.Status=="Pending"), Processing=await requests.CountAsync(x=>x.Status=="Processing"), Ready=await requests.CountAsync(x=>x.Status=="Ready for Release"), Released=await requests.CountAsync(x=>x.Status=="Released"), Recent=await requests.Include(x=>x.DocumentType).Where(x=>x.StudentId==student.StudentId).OrderByDescending(x=>x.DateRequested).Take(5).ToListAsync() });
        }
        if (User.IsInRole("Personnel")) return RedirectToAction("Index", "Requests");
        return RedirectToAction("Index", "Users");
    }
}
public class DashboardData { public int Total {get;set;} public int Pending {get;set;} public int Processing {get;set;} public int Ready {get;set;} public int Released {get;set;} public List<DWCC_Document_System.Models.DocumentRequest> Recent {get;set;} = new(); }
