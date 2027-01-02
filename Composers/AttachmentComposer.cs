using POC.Models;
using POC.Notifications;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Notifications;

namespace POC.Composers;

// Umbraco finds this class by itself when the site starts.
public class AttachmentComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.Configure<AttachmentSettings>(builder.Config.GetSection("Attachments"));
        builder.AddNotificationHandler<MediaSavingNotification, AttachmentValidationHandler>();
    }
}
