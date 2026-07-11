using MesjUygulamasi.Models;
using MesjUygulamasi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MesjUygulamasi.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Message> Messages { get; set; }
    }
}
