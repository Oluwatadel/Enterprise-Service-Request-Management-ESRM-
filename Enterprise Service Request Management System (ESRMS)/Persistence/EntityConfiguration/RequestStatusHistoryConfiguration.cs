

using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Persistence.EntityConfiguration
{
    public class RequestStatusHistoryConfiguration : IEntityTypeConfiguration<RequestStatusHistory>
    {
        public void Configure(EntityTypeBuilder<RequestStatusHistory> builder)
        {
            builder.ToTable("request_status_history");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Id)
                .HasColumnName("id")
                .HasColumnType("uuid")
                .IsRequired();
            builder.Property(r => r.ChangedById)
                .HasColumnName("changed_by_id")
                .HasColumnType("uuid")
                .IsRequired();
            builder.Property(r => r.PreviousStatus)
                .HasColumnName("previous_status")
                .HasConversion(new EnumToStringConverter<RequestStatus>())
                .HasColumnType("varchar(50)")
                .IsRequired(false);
            builder.Property(r => r.NewStatus)
                .HasColumnName("new_status")
                .HasConversion(new EnumToStringConverter<RequestStatus>())
                .HasColumnType("varchar(50)")
                .IsRequired();
            builder.Property(r => r.Reason)
                .HasColumnName("reason")
                .HasColumnType("text")
                .IsRequired(false);

            builder.Property(r => r.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp")
                .IsRequired();

            builder.HasOne(r => r.ChangedBy)
                .WithMany()
                .HasForeignKey(r => r.ChangedById)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.ServiceRequest)
                .WithMany(request => request.StatusHistories)
                .HasForeignKey(r => r.ServiceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(rc => new
            {
                rc.ChangedById,
                rc.ServiceRequestId,
                rc.CreatedAt,
                rc.NewStatus,
                rc.PreviousStatus
            });
        }
    }
}
