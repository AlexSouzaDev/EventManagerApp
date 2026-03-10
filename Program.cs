using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using EventManagerApp;
using EventManagerApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

// Register the session state service as a singleton so it persists across navigation
builder.Services.AddSingleton<SessionStateService>();
// Register the event data service
builder.Services.AddSingleton<EventService>();

await builder.Build().RunAsync();
