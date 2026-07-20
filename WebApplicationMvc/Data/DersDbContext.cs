using Microsoft.EntityFrameworkCore;

namespace WebApplicationMvc.Data
{
    public class DersDbContext : DbContext
    {
        public DbSet<Cari>Cariler {  get; set; }
        public DbSet<Stok>Stoklar { get; set; }


        public DersDbContext(DbContextOptions options) : base(options) 
        {
            
        }
    }
}
