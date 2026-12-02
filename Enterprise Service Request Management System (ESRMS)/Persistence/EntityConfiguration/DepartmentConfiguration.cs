using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Persistence.EntityConfiguration
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("departments");
            builder.HasKey(d => d.Id);
            builder.Property(d => d.Id)
                .HasColumnName("id")
                .HasColumnType("uuid")
                .IsRequired();
            builder.Property(d => d.Name)
                .HasColumnType("varchar(100)")
                .HasColumnName("name")
                .IsRequired();
            builder.Property(d => d.Description)
                .HasColumnType("text")
                .HasColumnName("description")
                .IsRequired(false);
            builder.Property(d => d.CreateDate)
                .HasColumnName("create_date")
                .IsRequired();
            builder.Property(d => d.CreatedBy)
                .HasColumnName("created_by")
                .IsRequired(false);
            builder.HasIndex(d => new
            {
                d.Name,
                d.CreateDate
            });
        }
    }
}
