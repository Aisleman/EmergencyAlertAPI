using EmergencyAlertAPI.Web.Components;
using EmergencyAlertAPI.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Blazor services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register HTTP client for the Emergency Alert API
builder.Services.AddHttpClient("EmergencyAlertAPI", client =>
{
    client.BaseAddress = new Uri("https://emergencyalertapi-production.up.railway.app/");
});

builder.Services.AddScoped<AuthSession>();
builder.Services.AddScoped<EmergencyApiClient>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();