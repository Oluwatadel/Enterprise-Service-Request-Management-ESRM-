using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Persistence.EntityConfiguration
{
    public class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            builder.ToTable("application_roles");

            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id)
                .HasColumnName("id")
                .HasColumnType("uuid")
                .IsRequired();

            builder.Property(r => r.Name)
                .HasColumnType("varchar(100)")
                .HasColumnName("name")
                .IsRequired();

            builder.Property(r => r.Description)
                .HasColumnType("text")
                .HasColumnName("description")
                .IsRequired(false);

            builder.HasIndex(r => new
            {
                r.Name
            });
        }
    }
}
