using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Protocolo.Api.Modules.Access.Domain;
using Protocolo.Api.Modules.Files.Domain;
using Protocolo.Api.Modules.Requests.Domain;

namespace Protocolo.Api.Shared.Persistence.Configurations;

public sealed class FileVersionConfiguration : IEntityTypeConfiguration<FileVersion>
{
    public void Configure(EntityTypeBuilder<FileVersion> builder)
    {
        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
        builder.Property(x => x.StorageKey).HasMaxLength(400);
        builder.Property(x => x.OriginalName).HasMaxLength(260);
        builder.Property(x => x.ContentType).HasMaxLength(150);
        builder.HasIndex(x => x.StorageKey).IsUnique();
        builder.HasIndex(x => new { x.DocumentRequestId, x.Number }).IsUnique();
        builder.HasOne<DocumentRequest>().WithMany().HasForeignKey(x => x.DocumentRequestId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.UploadedById).OnDelete(DeleteBehavior.Restrict);

        builder.HasEnumCheck<FileVersionType>("file_versions", "type");
        builder.HasCheck("ck_file_versions_number", "number >= 1");
        builder.HasCheck("ck_file_versions_size_in_bytes", "size_in_bytes >= 0");
    }
}
