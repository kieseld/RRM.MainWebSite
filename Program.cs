using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.Encodings.Web;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/customer-account-request", async (HttpContext context, IConfiguration configuration) =>
{
    var form = await context.Request.ReadFormAsync();
    var request = new CustomerAccountRequest(
        form["firstName"].ToString().Trim(),
        form["lastName"].ToString().Trim(),
        form["businessName"].ToString().Trim(),
        form["phone"].ToString().Trim(),
        form["email"].ToString().Trim(),
        form["businessDetails"].ToString().Trim(),
        form["website"].ToString().Trim());

    if (!string.IsNullOrWhiteSpace(request.Website))
    {
        return Results.Redirect("/customer-account-request/");
    }

    var errors = ValidateCustomerAccountRequest(request);
    if (errors.Count > 0)
    {
        return Results.Content(RenderFormResult("Customer Account Request", "Please check the form", errors, false, "/customer-account-request/"), "text/html; charset=utf-8", statusCode: StatusCodes.Status400BadRequest);
    }

    var emailSettings = configuration.GetSection("Email").Get<EmailSettings>() ?? new EmailSettings();
    if (string.IsNullOrWhiteSpace(emailSettings.Smtp.Host))
    {
        return Results.Content(RenderFormResult("Customer Account Request", "Email is not configured", ["The request was valid, but email delivery is not configured yet. Add SMTP settings to appsettings.json or environment variables."], false, "/customer-account-request/"), "text/html; charset=utf-8", statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    await SendCustomerAccountEmailAsync(request, emailSettings);
    return Results.Content(RenderFormResult("Customer Account Request", "Request sent", ["Thank you. Your customer account request has been sent to Red Rock Milling."], true, "/customer-account-request/"), "text/html; charset=utf-8");
});

app.MapPost("/contact", async (HttpContext context, IConfiguration configuration) =>
{
    var form = await context.Request.ReadFormAsync();
    var request = new ContactRequest(
        form["firstName"].ToString().Trim(),
        form["lastName"].ToString().Trim(),
        form["email"].ToString().Trim(),
        form["message"].ToString().Trim(),
        form["website"].ToString().Trim());

    if (!string.IsNullOrWhiteSpace(request.Website))
    {
        return Results.Redirect("/contact/");
    }

    var errors = ValidateContactRequest(request);
    if (errors.Count > 0)
    {
        return Results.Content(RenderFormResult("Contact Us", "Please check the form", errors, false, "/contact/"), "text/html; charset=utf-8", statusCode: StatusCodes.Status400BadRequest);
    }

    var emailSettings = configuration.GetSection("Email").Get<EmailSettings>() ?? new EmailSettings();
    if (string.IsNullOrWhiteSpace(emailSettings.Smtp.Host))
    {
        return Results.Content(RenderFormResult("Contact Us", "Email is not configured", ["The message was valid, but email delivery is not configured yet. Add SMTP settings to appsettings.json or environment variables."], false, "/contact/"), "text/html; charset=utf-8", statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    await SendContactEmailAsync(request, emailSettings);
    return Results.Content(RenderFormResult("Contact Us", "Message sent", ["Thank you. Your message has been sent to Red Rock Milling."], true, "/contact/"), "text/html; charset=utf-8");
});

app.Use(async (context, next) =>
{
    if (!HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsHead(context.Request.Method))
    {
        await next();
        return;
    }

    var requestPath = context.Request.Path.Value?.TrimEnd('/');
    if (string.IsNullOrEmpty(requestPath))
    {
        var homePagePath = Path.Combine(app.Environment.WebRootPath, "index.html");
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.SendFileAsync(homePagePath);
        return;
    }

    var staticPages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["/about"] = "about",
        ["/profiles"] = "profiles",
        ["/contact"] = "contact",
        ["/customer-account-request"] = "customer-account-request"
    };

    if (requestPath is not null && staticPages.TryGetValue(requestPath, out var pageFolder))
    {
        var pagePath = Path.Combine(app.Environment.WebRootPath, pageFolder, "index.html");
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.SendFileAsync(pagePath);
        return;
    }

    await next();
});

app.MapFallbackToFile("404.html");

app.Run();

static List<string> ValidateCustomerAccountRequest(CustomerAccountRequest request)
{
    var errors = new List<string>();

    if (string.IsNullOrWhiteSpace(request.FirstName))
    {
        errors.Add("First name is required.");
    }

    if (string.IsNullOrWhiteSpace(request.LastName))
    {
        errors.Add("Last name is required.");
    }

    if (string.IsNullOrWhiteSpace(request.BusinessName))
    {
        errors.Add("Business name is required.");
    }

    if (string.IsNullOrWhiteSpace(request.Phone))
    {
        errors.Add("Phone is required.");
    }

    if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@'))
    {
        errors.Add("A valid email address is required.");
    }

    return errors;
}

static List<string> ValidateContactRequest(ContactRequest request)
{
    var errors = new List<string>();

    if (string.IsNullOrWhiteSpace(request.FirstName))
    {
        errors.Add("First name is required.");
    }

    if (string.IsNullOrWhiteSpace(request.LastName))
    {
        errors.Add("Last name is required.");
    }

    if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@'))
    {
        errors.Add("A valid email address is required.");
    }

    return errors;
}

static async Task SendCustomerAccountEmailAsync(CustomerAccountRequest request, EmailSettings settings)
{
    using var message = new MailMessage
    {
        From = new MailAddress(settings.FromEmail, settings.FromName),
        Subject = $"Customer account request - {request.BusinessName}",
        Body = BuildCustomerAccountEmailBody(request),
        IsBodyHtml = false
    };

    message.To.Add(settings.ToEmail);
    message.ReplyToList.Add(new MailAddress(request.Email, $"{request.FirstName} {request.LastName}"));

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

static async Task SendContactEmailAsync(ContactRequest request, EmailSettings settings)
{
    using var message = new MailMessage
    {
        From = new MailAddress(settings.FromEmail, settings.FromName),
        Subject = $"Website contact message - {request.FirstName} {request.LastName}",
        Body = BuildContactEmailBody(request),
        IsBodyHtml = false
    };

    message.To.Add(settings.ToEmail);
    message.ReplyToList.Add(new MailAddress(request.Email, $"{request.FirstName} {request.LastName}"));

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

static string BuildCustomerAccountEmailBody(CustomerAccountRequest request)
{
    var body = new StringBuilder();
    body.AppendLine("New Red Rock Milling customer account request");
    body.AppendLine();
    body.AppendLine($"Name: {request.FirstName} {request.LastName}");
    body.AppendLine($"Business Name: {request.BusinessName}");
    body.AppendLine($"Phone: {request.Phone}");
    body.AppendLine($"Email: {request.Email}");
    body.AppendLine();
    body.AppendLine("Tell us a little about your business:");
    body.AppendLine(string.IsNullOrWhiteSpace(request.BusinessDetails) ? "(not provided)" : request.BusinessDetails);
    return body.ToString();
}

static string BuildContactEmailBody(ContactRequest request)
{
    var body = new StringBuilder();
    body.AppendLine("New Red Rock Milling contact message");
    body.AppendLine();
    body.AppendLine($"Name: {request.FirstName} {request.LastName}");
    body.AppendLine($"Email: {request.Email}");
    body.AppendLine();
    body.AppendLine("Message:");
    body.AppendLine(string.IsNullOrWhiteSpace(request.Message) ? "(not provided)" : request.Message);
    return body.ToString();
}

static string RenderFormResult(string kicker, string title, IReadOnlyList<string> messages, bool success, string backPath)
{
    var encodedTitle = HtmlEncoder.Default.Encode(title);
    var encodedKicker = HtmlEncoder.Default.Encode(kicker);
    var encodedBackPath = HtmlEncoder.Default.Encode(backPath);
    var messageItems = string.Join(Environment.NewLine, messages.Select(message => $"<p>{HtmlEncoder.Default.Encode(message)}</p>"));
    var statusClass = success ? "form-result success" : "form-result error";

    return $$"""
        <!doctype html>
        <html lang="en">
        <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>{{encodedTitle}} | Red Rock Milling</title>
            <link rel="icon" type="image/png" href="/favicon.png">
            <link rel="stylesheet" href="/styles.css">
        </head>
        <body>
            <header class="site-header">
                <a class="brand" href="/" aria-label="Red Rock Milling home">
                    <img src="/assets/RedRockMillingLogo-3-2022.png" alt="Red Rock Milling">
                </a>
                <div class="header-info">St. George, Utah | Office Hours Monday - Thursday 9-3 MST</div>
                <nav class="site-nav" aria-label="Main navigation">
                    <a href="/">Red Rock Milling</a>
                    <a href="/about/">About</a>
                    <a href="/profiles/">Profiles</a>
                    <a href="/contact/">Contact Us</a>
                </nav>
                <a class="header-login" href="https://redrockmilling.allmoxy.com/public/login/" target="_blank" rel="noopener">Customer Login</a>
            </header>
            <main>
                <section class="{{statusClass}}">
                    <p class="section-kicker">{{encodedKicker}}</p>
                    <h1>{{encodedTitle}}</h1>
                    {{messageItems}}
                    <div class="button-row">
                        <a class="primary-button" href="{{encodedBackPath}}">Back to form</a>
                        <a class="secondary-button" href="/">Return home</a>
                    </div>
                </section>
            </main>
        </body>
        </html>
        """;
}

sealed record CustomerAccountRequest(
    string FirstName,
    string LastName,
    string BusinessName,
    string Phone,
    string Email,
    string BusinessDetails,
    string Website);

sealed record ContactRequest(
    string FirstName,
    string LastName,
    string Email,
    string Message,
    string Website);

sealed class EmailSettings
{
    public string ToEmail { get; set; } = "ydonna@redrockmilling.com";
    public string FromEmail { get; set; } = "no-reply@redrockmilling.com";
    public string FromName { get; set; } = "Red Rock Milling Website";
    public SmtpSettings Smtp { get; set; } = new();
}

sealed class SmtpSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
