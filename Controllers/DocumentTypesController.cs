using DWCC_Document_System.Data;
using DWCC_Document_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DWCC_Document_System.Controllers;
[Authorize(Roles="Administrator")]
public class DocumentTypesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()=>View(await db.DocumentTypes.OrderBy(x=>x.DocumentName).ToListAsync());
    public IActionResult Create()=>View(new DocumentType());
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(DocumentType item){if(!ModelState.IsValid)return View(item);db.DocumentTypes.Add(item);await db.SaveChangesAsync();TempData["Success"]="Document type added.";return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Edit(int id){var item=await db.DocumentTypes.FindAsync(id);return item==null?NotFound():View(item);}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Edit(DocumentType item){if(!ModelState.IsValid)return View(item);db.DocumentTypes.Update(item);await db.SaveChangesAsync();TempData["Success"]="Document type updated.";return RedirectToAction(nameof(Index));}
}
