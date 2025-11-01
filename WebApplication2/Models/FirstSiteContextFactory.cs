using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FirstSite.Data
{
    public class FirstSiteContextFactory : IDesignTimeDbContextFactory<FirstSiteContext>
    {
        public FirstSiteContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<FirstSiteContext>();

            
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=FirstSiteDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new FirstSiteContext(optionsBuilder.Options);
        }
    }
}

