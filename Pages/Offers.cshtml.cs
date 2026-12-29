using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OneNZMasterton.Data;
using OneNZMasterton.Models;
namespace OneNZMasterton.Pages;
public class OffersModel(AppDbContext db, IWebHostEnvironment env):PageModel
{
 public List<DeviceOffer> Offers{get;set;}=[];
 [BindProperty] public IFormFile? FileUpload{get;set;}
 [BindProperty] public string Notes{get;set;}="";
 [BindProperty] public DateTime? ExpiresOn{get;set;}
 public async Task OnGetAsync()=>Offers=await db.DeviceOffers.OrderByDescending(x=>x.UploadedUtc).ToListAsync();
 public async Task<IActionResult> OnPostAsync(){
  if(FileUpload is null){ModelState.AddModelError("FileUpload","Choose a file.");Offers=await db.DeviceOffers.OrderByDescending(x=>x.UploadedUtc).ToListAsync();return Page();}
  var ext=Path.GetExtension(FileUpload.FileName).ToLowerInvariant();
  if(!new[]{".jpg",".jpeg",".png",".webp",".pdf"}.Contains(ext)||FileUpload.Length==0||FileUpload.Length>15*1024*1024){ModelState.AddModelError("FileUpload","Use JPG, PNG, WEBP or PDF, up to 15 MB.");Offers=await db.DeviceOffers.OrderByDescending(x=>x.UploadedUtc).ToListAsync();return Page();}
  var stored=Guid.NewGuid().ToString("N")+ext;var folder=Path.Combine(env.WebRootPath,"uploads");Directory.CreateDirectory(folder);
  await using(var fs=System.IO.File.Create(Path.Combine(folder,stored)))await FileUpload.CopyToAsync(fs);
  db.DeviceOffers.Add(new DeviceOffer{StoredFileName=stored,OriginalFileName=Path.GetFileName(FileUpload.FileName),Notes=Notes.Trim(),ExpiresOn=ExpiresOn,UploadedBy=User.Identity?.Name??"Staff"});
  await db.SaveChangesAsync();TempData["Message"]="Offer uploaded.";return RedirectToPage();
 }
}