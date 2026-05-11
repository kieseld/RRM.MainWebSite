# RRM Main Website

This is the Blazor Server website for Red Rock Milling. It uses Razor components for the pages and layout, keeps images and styles under `wwwroot`, and sends the contact and customer account request forms through SMTP.

## Run locally

```powershell
dotnet run
```

Then open:

```text
http://localhost:57825
```

## Deploy

Deploy this project as an ASP.NET Core web app, such as Azure App Service. Because the forms run server-side and send email, this is no longer a pure static site.

## Form Email

The contact form and customer account request form send the form contents by SMTP. Configure these settings in Azure App Service application settings, user secrets, or `appsettings.json`:

```text
Email__ToEmail=ydonna@redrockmilling.com
Email__FromEmail=no-reply@redrockmilling.com
Email__FromName=Red Rock Milling Website
Email__Smtp__Host=smtp.example.com
Email__Smtp__Port=587
Email__Smtp__EnableSsl=true
Email__Smtp__UserName=your-smtp-user
Email__Smtp__Password=your-smtp-password
```

Do not commit real SMTP passwords to source control.
