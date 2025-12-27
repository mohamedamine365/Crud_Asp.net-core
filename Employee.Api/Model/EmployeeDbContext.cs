using Microsoft.EntityFrameworkCore;

namespace Employee.Api.Model
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options)
            : base(options)
        {
        }

        // Important : le nom ici doit correspondre à ce que vous utilisez dans le contrôleur
        public DbSet<EmployeeData> employeeMaster { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration explicite de la table
            modelBuilder.Entity<EmployeeData>()
                .ToTable("employeeMaster"); // Nom exact de votre table SQL Server
        }
    }
}