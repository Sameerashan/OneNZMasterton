namespace OneNZMasterton.Models;
public class DeviceOffer
{
    public int Id { get; set; }
    public string StoredFileName { get; set; } = "";
    public string OriginalFileName { get; set; } = "";
    public string Notes { get; set; } = "";
    public DateTime UploadedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresOn { get; set; }
    public string UploadedBy { get; set; } = "";
}
