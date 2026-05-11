using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Options;
using RRM.MainWebSite.Models;

namespace RRM.MainWebSite.Services;

public sealed class FormEmailService(IOptions<EmailSettings> options)
{
    private readonly EmailSettings settings = options.Value;

    public async Task SendCustomerAccountRequestAsync(CustomerAccountRequestModel request)
    {
        EnsureConfigured();

        using var message = new MailMessage
        {
            From = new MailAddress(settings.FromEmail, settings.FromName),
            Subject = $"Customer account request - {request.BusinessName.Trim()}",
            Body = BuildCustomerAccountEmailBody(request),
            IsBodyHtml = false
        };

        message.To.Add(settings.ToEmail);
        message.ReplyToList.Add(new MailAddress(request.Email.Trim(), $"{request.FirstName.Trim()} {request.LastName.Trim()}"));

        await SendAsync(message);
    }

    public async Task SendContactAsync(ContactFormModel request)
    {
        EnsureConfigured();

        using var message = new MailMessage
        {
            From = new MailAddress(settings.FromEmail, settings.FromName),
            Subject = $"Website contact message - {request.FirstName.Trim()} {request.LastName.Trim()}",
            Body = BuildContactEmailBody(request),
            IsBodyHtml = false
        };

        message.To.Add(settings.ToEmail);
        message.ReplyToList.Add(new MailAddress(request.Email.Trim(), $"{request.FirstName.Trim()} {request.LastName.Trim()}"));

        await SendAsync(message);
    }

    private async Task SendAsync(MailMessage message)
    {
        using var client = new SmtpClient(settings.Smtp.Host, settings.Smtp.Port)
        {
            EnableSsl = settings.Smtp.EnableSsl
        };

        if (!string.IsNullOrWhiteSpace(settings.Smtp.UserName))
        {
            client.Credentials = new NetworkCredential(settings.Smtp.UserName, settings.Smtp.Password);
        }

        await client.SendMailAsync(message);
    }

    private void EnsureConfigured()
    {
        if (string.IsNullOrWhiteSpace(settings.Smtp.Host))
        {
            throw new FormEmailConfigurationException();
        }
    }

    private static string BuildCustomerAccountEmailBody(CustomerAccountRequestModel request)
    {
        var body = new StringBuilder();
        body.AppendLine("New Red Rock Milling customer account request");
        body.AppendLine();
        body.AppendLine($"Name: {request.FirstName.Trim()} {request.LastName.Trim()}");
        body.AppendLine($"Business Name: {request.BusinessName.Trim()}");
        body.AppendLine($"Phone: {request.Phone.Trim()}");
        body.AppendLine($"Email: {request.Email.Trim()}");
        body.AppendLine();
        body.AppendLine("Tell us a little about your business:");
        body.AppendLine(string.IsNullOrWhiteSpace(request.BusinessDetails) ? "(not provided)" : request.BusinessDetails.Trim());
        return body.ToString();
    }

    private static string BuildContactEmailBody(ContactFormModel request)
    {
        var body = new StringBuilder();
        body.AppendLine("New Red Rock Milling contact message");
        body.AppendLine();
        body.AppendLine($"Name: {request.FirstName.Trim()} {request.LastName.Trim()}");
        body.AppendLine($"Email: {request.Email.Trim()}");
        body.AppendLine();
        body.AppendLine("Message:");
        body.AppendLine(string.IsNullOrWhiteSpace(request.Message) ? "(not provided)" : request.Message.Trim());
        return body.ToString();
    }
}
