using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace OneNZMasterton.Pages;
[Authorize(Policy="AdminOnly")]
public class StaffModel(UserManager<IdentityUser> users):PageModel
{
 public List<IdentityUser> Staff{get;set;}=[];
 [BindProperty] public string Email{get;set;}="";
 [BindProperty] public string Password{get;set;}="";
 public string? Message{get;set;}
 public async Task OnGetAsync()=>Staff=users.Users.OrderBy(x=>x.Email).ToList();
 public async Task<IActionResult> OnPostAsync(){var u=new IdentityUser{UserName=Email.Trim(),Email=Email.Trim(),EmailConfirmed=true};var r=await users.CreateAsync(u,Password);if(r.Succeeded){await users.AddToRoleAsync(u,"Staff");TempData["Message"]="Staff account created.";return RedirectToPage();}foreach(var e in r.Errors)ModelState.AddModelError("",e.Description);Staff=users.Users.ToList();return Page();}
}