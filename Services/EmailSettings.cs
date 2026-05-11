namespace RRM.MainWebSite.Services;

public sealed class EmailSettings
{
    public string ToEmail { get; set; } = "ydonna@redrockmilling.com";
    public string FromEmail { get; set; } = "no-reply@redrockmilling.com";
    public string FromName { get; set; } = "Red Rock Milling Website";
    public SmtpSettings Smtp { get; set; } = new();
}

public sealed class SmtpSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
