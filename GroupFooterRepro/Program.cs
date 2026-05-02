using Syncfusion.Blazor;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

builder.Services.AddSyncfusionBlazor();

// Replace with your own Syncfusion license key.
// The crash occurs before license validation, so a community/trial key is fine.
Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("YOUR_LICENSE_KEY_HERE");

var app = builder.Build();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<GroupFooterRepro.Components.App>()
   .AddInteractiveServerRenderMode();

app.Run();
