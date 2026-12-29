using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OneNZMasterton.Models;
namespace OneNZMasterton.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext(options)
{
    public DbSet<DeviceOffer> DeviceOffers => Set<DeviceOffer>();
}
