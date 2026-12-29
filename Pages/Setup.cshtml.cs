using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OneNZMasterton.Data;
namespace OneNZMasterton.Pages;
public class SetupModel(UserManager<IdentityUser> users, AppDbContext db) : PageModel
{
 [BindProperty] public string Email {get;set;}="";
 [BindProperty] public string Password {get;set;}="";
 [BindProperty] public string ConfirmPassword {get;set;}="";
 public bool SetupNeeded {get;set;}
 public async Task OnGetAsync()=>SetupNeeded= !db.Users.Any();
 public async Task<IActionResult> OnPostAsync(){
  if(db.Users.Any()) return RedirectToPage("/Login");
  SetupNeeded=true;
  if(string.IsNullOrWhiteSpace(Email)||Password!=ConfirmPassword){ModelState.AddModelError("", "Enter an email and matching passwords.");return Page();}
  var user=new IdentityUser{UserName=Email.Trim(),Email=Email.Trim(),EmailConfirmed=true};
  var result=await users.CreateAsync(user,Password);
  if(!result.Succeeded){foreach(var e in result.Errors)ModelState.AddModelError("",e.Description);return Page();}
  await users.AddToRoleAsync(user,"Admin");
  return RedirectToPage("/Login",new{created="1"});
 }
}
