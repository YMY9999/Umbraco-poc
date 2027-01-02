namespace POC.Models;

// Filled from the "Attachments" section in appsettings.json.
public class AttachmentSettings
{
    public string FolderName { get; set; } = "";

    public string[] AllowedExtensions { get; set; } = [];

    public int MaxSizeInMb { get; set; }
}
