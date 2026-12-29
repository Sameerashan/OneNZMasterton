using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace OneNZMasterton.Pages;
public class LogoutModel(SignInManager<IdentityUser> signIn):PageModel{public async Task<IActionResult> OnPostAsync(){await signIn.SignOutAsync();return RedirectToPage("/Login");}}