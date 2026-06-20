using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;


namespace _2526_2221050211_BaiThi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<MaNCC> MaNCCs;
        public DbSet<TenNCC> TenNCCs;

    }
}