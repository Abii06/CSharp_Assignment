
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LearnerProgress.Data
{
    public class LearnerDbContextFactory : IDesignTimeDbContextFactory<LearnerDbContext>
    {
        public LearnerDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LearnerDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=LearnerProgressDB;Trusted_Connection=True;TrustServerCertificate=True;");

            return new LearnerDbContext(optionsBuilder.Options);
        }
    }
}
