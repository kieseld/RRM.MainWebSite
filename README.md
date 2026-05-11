# Red Rock Milling Static Site

This is a small ASP.NET Core static-file host for the migrated Red Rock Milling site. It follows the same shape as PilotCareerPro.Web: a .NET web project at the root, plain HTML/CSS/assets under `wwwroot`, and lightweight route handling in `Program.cs`.

## Run locally

```powershell
dotnet run
```

Then open:

```text
http://localhost:57825
```

## Deploy

Deploy this project as an ASP.NET Core web app, or deploy the contents of `wwwroot` to Azure Static Web Apps if you want a pure static deployment.

## Form Email

The contact form and customer account request form post to the ASP.NET Core app and send the form contents by SMTP. Configure these settings in Azure App Service application settings, user secrets, or `appsettings.json`:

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
