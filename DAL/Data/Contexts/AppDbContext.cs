using DAL.Models.DepartmentModule;
using DAL.Models.EmployeeModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Reflection;

namespace DAL.Data.Contexts
{
    public class AppDbContext(DbContextOptions<AppDbContext>options):IdentityDbContext<ApplicationUser>(options)
    {
    
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee>Employees { get; set; }
       

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
    }
}
