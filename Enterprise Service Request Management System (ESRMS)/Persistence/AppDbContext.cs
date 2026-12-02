using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Persistence
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Department> Departments => Set<Department>();

        public DbSet<RequestCategory> RequestCategories => Set<RequestCategory>();

        public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();

        public DbSet<RequestComment> RequestComments => Set<RequestComment>();

        public DbSet<RequestStatusHistory> RequestStatusHistories => Set<RequestStatusHistory>();
        public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
        public DbSet<ApplicationRole> ApplicationRoles => Set<ApplicationRole>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
