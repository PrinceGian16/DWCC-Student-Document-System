using System.Security.Claims;
using DWCC_Document_System.Data;
using DWCC_Document_System.Models;
using DWCC_Document_System.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace DWCC_Document_System.Controllers;
[Authorize]
public class RequestsController(ApplicationDbContext db) : Controller
{
    private int CurrentId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    [Authorize(Roles="Student")]
    public async Task<IActionResult> Create() { ViewBag.DocumentTypes = new SelectList(await db.DocumentTypes.Where(x=>x.Availability).ToListAsync(), "DocumentTypeId", "DocumentName"); return View(new RequestViewModel()); }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles="Student")]
    public async Task<IActionResult> Create(RequestViewModel model)
    {
        var student = await db.Students.FirstOrDefaultAsync(x=>x.UserId==CurrentId);
        var type = await db.DocumentTypes.FirstOrDefaultAsync(x=>x.DocumentTypeId==model.DocumentTypeId && x.Availability);
        if (student == null) ModelState.AddModelError("", "Your student profile is not set up. Contact the administrator.");
        if (type == null) ModelState.AddModelError("DocumentTypeId", "Select an available document type.");
        if (!ModelState.IsValid) { ViewBag.DocumentTypes = new SelectList(await db.DocumentTypes.Where(x=>x.Availability).ToListAsync(), "DocumentTypeId", "DocumentName", model.DocumentTypeId); return View(model); }
        var request = new DocumentRequest { StudentId=student!.StudentId, DocumentTypeId=type!.DocumentTypeId, Purpose=model.Purpose, NumberOfCopies=model.NumberOfCopies, TotalAmount=type.Fee*model.NumberOfCopies, Remarks=model.AdditionalRemarks, Status="Pending", PaymentMethod="Manual Payment", PaymentStatus="Unpaid" };
        db.DocumentRequests.Add(request); await db.SaveChangesAsync();
        db.StatusHistory.Add(new StatusHistory { RequestId=request.RequestId, UpdatedBy=CurrentId, Status="Pending", Remarks="Request submitted by student." }); await db.SaveChangesAsync();
        TempData["Success"] = $"Request submitted. Estimated fee: ₱{request.TotalAmount:N2}. Please follow the school's manual payment instructions.";
        return RedirectToAction(nameof(MyRequests));
    }
    [Authorize(Roles="Student")]
    public async Task<IActionResult> MyRequests(string? search, string? status)
    {
        var student = await db.Students.FirstOrDefaultAsync(x=>x.UserId==CurrentId);
        var query = db.DocumentRequests.Include(x=>x.DocumentType).Where(x=>x.StudentId==student!.StudentId);
        if (!string.IsNullOrWhiteSpace(search)) query=query.Where(x=>x.DocumentType!.DocumentName.Contains(search) || x.RequestId.ToString().Contains(search));
        if (!string.IsNullOrWhiteSpace(status)) query=query.Where(x=>x.Status==status);
        ViewBag.Search=search; ViewBag.Status=status;
        return View(await query.OrderByDescending(x=>x.DateRequested).ToListAsync());
    }
    [Authorize(Roles="Student,Personnel,Administrator")]
    public async Task<IActionResult> Details(int id)
    {
        var q=db.DocumentRequests.Include(x=>x.Student)!.ThenInclude(x=>x!.User).Include(x=>x.DocumentType).Include(x=>x.History).ThenInclude(x=>x.UpdatedByUser).Include(x=>x.ReleaseRecord).AsQueryable();
        var item=await q.FirstOrDefaultAsync(x=>x.RequestId==id); if(item==null) return NotFound();
        if(User.IsInRole("Student")) { var student=await db.Students.FirstOrDefaultAsync(x=>x.UserId==CurrentId); if(student==null || item.StudentId!=student.StudentId) return Forbid(); }
        return View(item);
    }
    [Authorize(Roles="Personnel,Administrator")]
    public async Task<IActionResult> Index(string? search,string? status)
    {
        var q=db.DocumentRequests.Include(x=>x.Student)!.ThenInclude(x=>x!.User).Include(x=>x.DocumentType).AsQueryable();
        if(!string.IsNullOrWhiteSpace(search)) q=q.Where(x=>x.Student!.User!.FullName.Contains(search) || x.Student.StudentNumber.Contains(search) || x.DocumentType!.DocumentName.Contains(search));
        if(!string.IsNullOrWhiteSpace(status)) q=q.Where(x=>x.Status==status);
        ViewBag.Total=await db.DocumentRequests.CountAsync(); ViewBag.Pending=await db.DocumentRequests.CountAsync(x=>x.Status=="Pending"); ViewBag.Processing=await db.DocumentRequests.CountAsync(x=>x.Status=="Processing"); ViewBag.Ready=await db.DocumentRequests.CountAsync(x=>x.Status=="Ready for Release"); ViewBag.Released=await db.DocumentRequests.CountAsync(x=>x.Status=="Released"); ViewBag.Search=search; ViewBag.Status=status;
        return View(await q.OrderByDescending(x=>x.DateRequested).ToListAsync());
    }
    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Personnel,Administrator")]
    public async Task<IActionResult> UpdateStatus(int id,string status,string? remarks)
    {
        var item=await db.DocumentRequests.FindAsync(id); if(item==null)return NotFound();
        var allowed=new[]{"Processing","Ready for Release","Rejected"}; if(!allowed.Contains(status)) return BadRequest();
        if(item.Status=="Released") { TempData["Error"]="Released requests cannot be changed."; return RedirectToAction(nameof(Details),new{id}); }
        item.Status=status; item.Remarks=remarks;
        db.StatusHistory.Add(new StatusHistory{RequestId=id,UpdatedBy=CurrentId,Status=status,Remarks=remarks}); await db.SaveChangesAsync();
        TempData["Success"]="Request status updated."; return RedirectToAction(nameof(Details),new{id});
    }
    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Personnel,Administrator")]
    public async Task<IActionResult> ConfirmRelease(int id,string? claimReference)
    {
        var item=await db.DocumentRequests.FindAsync(id); if(item==null)return NotFound();
        if(item.Status!="Ready for Release") { TempData["Error"]="Only requests marked Ready for Release can be released."; return RedirectToAction(nameof(Details),new{id}); }
        item.Status="Released"; db.ReleaseRecords.Add(new ReleaseRecord{RequestId=id,ReleasedBy=CurrentId,ClaimReference=string.IsNullOrWhiteSpace(claimReference)?$"DWCC-{id:000000}":claimReference});
        db.StatusHistory.Add(new StatusHistory{RequestId=id,UpdatedBy=CurrentId,Status="Released",Remarks="Document release confirmed."}); await db.SaveChangesAsync();
        TempData["Success"]="Document release recorded."; return RedirectToAction(nameof(Details),new{id});
    }
}
