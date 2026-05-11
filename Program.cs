using RRM.MainWebSite.Components;
using RRM.MainWebSite.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<FormEmailService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.Use(async (context, next) =>
{
    if ((HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method))
        && context.Request.Path.HasValue
        && context.Request.Path.Value.Length > 1
        && context.Request.Path.Value.EndsWith('/'))
    {
        var queryString = context.Request.QueryString.HasValue ? context.Request.QueryString.Value : string.Empty;
        context.Response.Redirect(context.Request.Path.Value.TrimEnd('/') + queryString);
        return;
    }

    await next();
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
