namespace Protocolo.Api.Modules.Files.Domain;

public sealed class FileVersion
{
    public long Id { get; set; }

    public long DocumentRequestId { get; set; }

    public int Number { get; set; }

    public FileVersionType Type { get; set; }

    public required string StorageKey { get; set; }

    public required string OriginalName { get; set; }

    public string? ContentType { get; set; }

    public long SizeInBytes { get; set; }

    public int UploadedById { get; set; }

    public DateTimeOffset UploadedAt { get; set; }
}
