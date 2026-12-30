using MathEasy_EtudeDesFonctions.Components;

var builder = WebApplication.CreateBuilder(args);

// Migration Razor Pages -> Blazor Server :
// AddRazorPages() est remplacé par les composants Razor interactifs (SignalR).
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// MapRazorPages() est remplacé par MapRazorComponents<App>()
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
