using Microsoft.EntityFrameworkCore;

namespace _2526_2221050211_BaiThi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
    }
}