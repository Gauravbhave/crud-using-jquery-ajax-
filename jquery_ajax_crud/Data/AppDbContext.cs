using jquery_ajax_crud.Models;
using Microsoft.EntityFrameworkCore;

namespace jquery_ajax_crud.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<BCountry> Mycountries { get; set; }
        public DbSet<BState> Mystates { get; set; }
        public DbSet<BCity> Mycities { get; set; }
        public DbSet<BVillege> Myvilleges { get; set; }
    }
}
