using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace OneNZMasterton.Pages;
public class LoginModel(SignInManager<IdentityUser> signIn) : PageModel
{
 [BindProperty] public string Email{get;set;}="";
 [BindProperty] public string Password{get;set;}="";
 [BindProperty] public bool RememberMe{get;set;}
 public string? Error{get;set;}
 public async Task<IActionResult> OnPostAsync(){var r=await signIn.PasswordSignInAsync(Email.Trim(),Password,RememberMe,true);if(r.Succeeded)return LocalRedirect(Url.Content("~/"));Error="Sign-in failed. Check your details or wait if the account is temporarily locked.";return Page();}
}
