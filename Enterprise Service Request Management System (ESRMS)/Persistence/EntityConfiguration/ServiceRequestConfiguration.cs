using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Persistence.EntityConfiguration
{
    public class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
    {
        public void Configure(EntityTypeBuilder<ServiceRequest> builder)
        {
            builder.ToTable("service_requests");
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Id)
                .HasColumnName("id")
                .HasColumnType("uuid")
                .IsRequired();

            builder.Property(s => s.Title)
                .HasColumnName("title")
                .HasColumnType("varchar(100)")
                .IsRequired();

            builder.Property(s => s.Description)
                .HasColumnName("description")
                .HasColumnType("text")
                .IsRequired(false);

            builder.Property(s => s.RequestStatus)
                .HasColumnName("request_status")
                .HasConversion<EnumToStringConverter<RequestStatus>>()
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(s => s.RequestPriority)
                .HasColumnName("request_priority")
                .HasConversion<EnumToStringConverter<RequestPriority>>()
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(s => s.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp")
                .IsRequired();

            builder.Property(s => s.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamp")
                .IsRequired(false);

        }
    }
}
