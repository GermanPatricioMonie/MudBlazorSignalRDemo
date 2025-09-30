using Microsoft.AspNetCore.ResponseCompression;
using MudBlazor.Services;
using MudBlazorSignalRDemo.Hubs;
using MudBlazorSignalRDemo.Services;
using notificaciones_realtime.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddMudServices();
builder.Services.AddSignalR();

builder.Services.AddResponseCompression(o =>
{
    o.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[] { "application/octet-stream" });
});

builder.Services.AddScoped<SignalRClientService>();

var app = builder.Build();

app.UseResponseCompression();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapHub<NotificacionHub>("/hubs/notificaciones");

app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();
