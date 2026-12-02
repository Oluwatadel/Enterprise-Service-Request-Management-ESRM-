using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Persistence.EntityConfiguration
{
    public class RequestCategoryConfiguration : IEntityTypeConfiguration<RequestCategory>
    {
        public void Configure(EntityTypeBuilder<RequestCategory> builder)
        {
            builder.ToTable("request_categories");

            builder.HasKey(rc => rc.Id);
            builder.Property(rc => rc.Id)
                .HasColumnName("id")
                .HasColumnType("uuid")
                .IsRequired();
            builder.Property(rc => rc.Name)
                .HasColumnType("varchar(100)")
                .HasColumnName("name")
                .IsRequired();

            builder.Property(rc => rc.Description)
                .HasColumnType("text")
                .HasColumnName("description")
                .IsRequired(false);

            builder.Property(rc => rc.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            builder.Property(rc => rc.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired(false);

            builder.HasMany(rc => rc.ServiceRequests)
                .WithOne(sr => sr.RequestCategory)
                .HasForeignKey(sr => sr.RequestCategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(rc => new
            {
                rc.Name
            });
        }
    }
}
