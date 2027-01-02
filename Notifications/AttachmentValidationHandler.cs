using Microsoft.Extensions.Options;
using POC.Models;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.IO;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.PropertyEditors;
using Umbraco.Cms.Core.Services;

namespace POC.Notifications;

// Runs every time a file is saved in the Media section, just before Umbraco stores it.
public class AttachmentValidationHandler(
    IOptionsMonitor<AttachmentSettings> options,
    IMediaService mediaService,
    MediaFileManager mediaFileManager,
    MediaUrlGeneratorCollection mediaUrlGenerators) : INotificationHandler<MediaSavingNotification>
{
    public void Handle(MediaSavingNotification notification)
    {
        var settings = options.CurrentValue;

        foreach (var media in notification.SavedEntities)
        {
            // Only check the Attachments folder, so images in other folders still work.
            if (mediaService.GetById(media.ParentId)?.Name != settings.FolderName) { continue; }

            var error = GetError(media, settings);
            if (error is null) { continue; }

            // Stops the save and shows the message to the editor.
            notification.CancelOperation(new EventMessage("Attachment not accepted", error, EventMessageType.Error));
            return;
        }
    }

    private string? GetError(IMedia media, AttachmentSettings settings)
    {
        // A folder has no file, so there is nothing to check.
        if (!media.TryGetMediaPath(Constants.Conventions.Media.File, mediaUrlGenerators, out var file) || file is null) { return null; }

        var extension = Path.GetExtension(file).TrimStart('.');
        if (!settings.AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            var allowed = string.Join(", ", settings.AllowedExtensions).ToUpperInvariant();
            return $"You uploaded a .{extension} file. Only these file types are allowed: {allowed}";
        }

        var fileSystem = mediaFileManager.FileSystem;
        var sizeInMb = fileSystem.GetSize(fileSystem.GetRelativePath(file)) / 1024d / 1024d;

        return sizeInMb > settings.MaxSizeInMb
            ? $"The file is {sizeInMb:0.##} MB. The maximum size is {settings.MaxSizeInMb} MB"
            : null;
    }
}
