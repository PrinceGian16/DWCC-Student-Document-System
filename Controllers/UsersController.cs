using DWCC_Document_System.Data;
using DWCC_Document_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DWCC_Document_System.Controllers;
[Authorize(Roles="Administrator")]
public class UsersController(ApplicationDbContext db, IPasswordHasher<AppUser> hasher) : Controller
{
    public async Task<IActionResult> Index(string? search) { var q=db.Users.Include(x=>x.Student).AsQueryable(); if(!string.IsNullOrWhiteSpace(search)) q=q.Where(x=>x.FullName.Contains(search)||x.Email.Contains(search)); ViewBag.Search=search; return View(await q.OrderBy(x=>x.FullName).ToListAsync()); }
    public IActionResult Create() => View(new UserFormModel());
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormModel model)
    {
        if(await db.Users.AnyAsync(x=>x.Email==model.Email)) ModelState.AddModelError("Email","Email already exists.");
        if(!ModelState.IsValid)return View(model);
        var user=new AppUser{FullName=model.FullName,Email=model.Email,Role=model.Role,AccountStatus="Active"}; user.PasswordHash=hasher.HashPassword(user,model.Password);
        db.Users.Add(user); await db.SaveChangesAsync();
        if(model.Role=="Student") db.Students.Add(new StudentProfile{UserId=user.UserId,StudentNumber=model.StudentNumber,Program=model.Program,YearLevel=model.YearLevel});
        await db.SaveChangesAsync(); TempData["Success"]="User account created."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var user = await db.Users.Include(x => x.Student).FirstOrDefaultAsync(x => x.UserId == id);
        if (user == null) return NotFound();
        return View(new EditUserFormModel { UserId=user.UserId, FullName=user.FullName, Email=user.Email, Role=user.Role, AccountStatus=user.AccountStatus, StudentNumber=user.Student?.StudentNumber ?? "", Program=user.Student?.Program ?? "", YearLevel=user.Student?.YearLevel ?? "" });
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditUserFormModel model)
    {
        var user = await db.Users.Include(x => x.Student).FirstOrDefaultAsync(x => x.UserId == model.UserId);
        if (user == null) return NotFound();
        if (await db.Users.AnyAsync(x => x.Email == model.Email && x.UserId != model.UserId)) ModelState.AddModelError("Email", "Email already exists.");
        if (!ModelState.IsValid) return View(model);
        user.FullName=model.FullName; user.Email=model.Email; user.Role=model.Role; user.AccountStatus=model.AccountStatus;
        if (model.Role == "Student")
        {
            if (user.Student == null) db.Students.Add(new StudentProfile { UserId=user.UserId, StudentNumber=model.StudentNumber, Program=model.Program, YearLevel=model.YearLevel });
            else { user.Student.StudentNumber=model.StudentNumber; user.Student.Program=model.Program; user.Student.YearLevel=model.YearLevel; }
        }
        else if (user.Student != null) db.Students.Remove(user.Student);
        if (!string.IsNullOrWhiteSpace(model.NewPassword)) user.PasswordHash=hasher.HashPassword(user, model.NewPassword);
        await db.SaveChangesAsync(); TempData["Success"]="User account updated."; return RedirectToAction(nameof(Index));
    }
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Toggle(int id) { var user=await db.Users.FindAsync(id); if(user==null)return NotFound(); if(user.Email==User.Identity!.Name){} user.AccountStatus=user.AccountStatus=="Active"?"Inactive":"Active"; await db.SaveChangesAsync(); TempData["Success"]="Account status updated."; return RedirectToAction(nameof(Index)); }
}
public class UserFormModel
{
    [System.ComponentModel.DataAnnotations.Required] public string FullName{get;set;}="";
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.EmailAddress] public string Email{get;set;}="";
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.MinLength(8)] public string Password{get;set;}="";
    [System.ComponentModel.DataAnnotations.Required] public string Role{get;set;}="Student";
    public string StudentNumber{get;set;}=""; public string Program{get;set;}=""; public string YearLevel{get;set;}="";
}

public class EditUserFormModel
{
    public int UserId {get;set;}
    [System.ComponentModel.DataAnnotations.Required] public string FullName{get;set;}="";
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.EmailAddress] public string Email{get;set;}="";
    public string? NewPassword{get;set;}
    [System.ComponentModel.DataAnnotations.Required] public string Role{get;set;}="Student";
    public string AccountStatus{get;set;}="Active";
    public string StudentNumber{get;set;}=""; public string Program{get;set;}=""; public string YearLevel{get;set;}="";
}
