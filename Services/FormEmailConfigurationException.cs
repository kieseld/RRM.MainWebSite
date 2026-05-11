namespace RRM.MainWebSite.Services;

public sealed class FormEmailConfigurationException : InvalidOperationException
{
    public FormEmailConfigurationException()
        : base("Email delivery is not configured yet. Add SMTP settings to appsettings.json or environment variables.")
    {
    }
}
