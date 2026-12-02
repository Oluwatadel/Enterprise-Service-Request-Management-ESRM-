using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Persistence.EntityConfiguration
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("application_user")
                .HasKey(u => u.Id);

            builder.Property(u => u.Id)
                .HasColumnName("id")
                .HasColumnType("uuid")
                .IsRequired();
            builder.Property(u => u.FirstName)
                .HasColumnName("firstname")
                .HasColumnType("varchar(100)")
                .IsRequired();

            builder.Property(u => u.LastName)
                .HasColumnName("lastname")
                .HasColumnType("varchar(100)")
                .IsRequired();

            builder.Property(u => u.EmployeeNumber)
                .HasColumnName("employee_number")
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(u => u.DepartmentId)
                .HasColumnName("department_id")
                .HasColumnType("uuid")
                .IsRequired();

            builder.HasOne(u => u.Department)
                .WithMany(d => d.Users)
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(u => u.IsActive)
                .HasColumnName("is_active")
                .HasColumnType("boolean")
                .IsRequired();

            builder.Property(u => u.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp")
                .IsRequired();

            builder.Property(u => u.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamp")
                .IsRequired(false);

            builder.Property(u => u.Email)
                .HasColumnName("email")
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.Property(u => u.NormalizedEmail)
                .HasColumnName("normalized_email")
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.Property(u => u.NormalizedUserName)
                .HasColumnName("normalized_username")
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.Property(u => u.PasswordHash)
                .HasColumnName("password_hash")
                .HasColumnType("text")
                .IsRequired();

            builder.HasMany(u => u.CreatedRequests)
                .WithOne(r => r.CreatedBy)
                .HasForeignKey(r => r.CreatedById)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.AssignedRequests)
                .WithOne(r => r.AssignedTo)
                .HasForeignKey(r => r.AssignedToId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(u => new
            {
                u.FirstName,
                u.LastName,
                u.EmployeeNumber
            });



        }
    }
}
