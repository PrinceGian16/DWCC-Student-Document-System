using DWCC_Document_System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DWCC_Document_System.Controllers;
[Authorize(Roles="Personnel,Administrator")]
public class ReportsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(DateTime? from,DateTime? to,string? status,int? documentTypeId)
    {
        var q=db.DocumentRequests.Include(x=>x.Student)!.ThenInclude(x=>x!.User).Include(x=>x.DocumentType).AsQueryable();
        if(from.HasValue)q=q.Where(x=>x.DateRequested.Date>=from.Value.Date); if(to.HasValue)q=q.Where(x=>x.DateRequested.Date<=to.Value.Date); if(!string.IsNullOrWhiteSpace(status))q=q.Where(x=>x.Status==status); if(documentTypeId.HasValue)q=q.Where(x=>x.DocumentTypeId==documentTypeId);
        ViewBag.From=from?.ToString("yyyy-MM-dd");ViewBag.To=to?.ToString("yyyy-MM-dd");ViewBag.Status=status;ViewBag.Types=await db.DocumentTypes.ToListAsync();ViewBag.SelectedType=documentTypeId;
        return View(await q.OrderByDescending(x=>x.DateRequested).ToListAsync());
    }
}
