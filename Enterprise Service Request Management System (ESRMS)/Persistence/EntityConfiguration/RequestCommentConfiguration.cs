
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Persistence.EntityConfiguration
{
    public class RequestCommentConfiguration : IEntityTypeConfiguration<RequestComment>
    {
        public void Configure(EntityTypeBuilder<RequestComment> builder)
        {
            builder.ToTable("request_comments");
            builder.HasKey(rc => rc.Id);
            builder.Property(rc => rc.Id)
                .HasColumnName("id")
                .HasColumnType("uuid")
                .IsRequired();
            builder.Property(rc => rc.CreatedById)
                .HasColumnName("created_by_id")
                .HasColumnType("uuid")
                .IsRequired();

            builder.Property(rc => rc.Comment)
                .HasColumnName("comment")
                .HasColumnType("text")
                .IsRequired();

            builder.Property(rc => rc.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp")
                .IsRequired();

            builder.Property(rc => rc.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamp")
                .IsRequired(false);

            builder.HasOne(comment => comment.ServiceRequest)
                .WithMany(request => request.Comments)
                .HasForeignKey(comment => comment.ServiceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(comment => comment.CreatedBy)
                .WithMany()
                .HasForeignKey(comment => comment.CreatedById)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(rc => new
            {
                rc.CreatedById,
                rc.CreatedAt
            });

        }
    }
}
