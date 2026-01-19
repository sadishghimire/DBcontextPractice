using Microsoft.EntityFrameworkCore;


namespace DBcontextpractice.Data
{
    public class AppDBcontext:DbContext
    {
        public AppDBcontext(DbContextOptions<AppDBcontext> options):base(options) 
        {
                
        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Language> Languages { get; set; } 
    }
}
