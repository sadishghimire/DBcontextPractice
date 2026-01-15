using Microsoft.EntityFrameworkCore;

namespace DBcontextpractice.Data
{
    public class AppDBcontext:DbContext
    {
        public AppDBcontext(DbContextOptions<AppDBcontext> options):base(options) 
        {
                
        }
    }
}
