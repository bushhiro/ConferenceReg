using ConferenceReg.Front;
using ConferenceReg.Front.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Адрес API берётся из wwwroot/appsettings.json (параметр ApiBaseAddress)
var apiBaseAddress = builder.Configuration["ApiBaseAddress"] ?? "https://localhost:7001/";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseAddress) });

builder.Services.AddScoped<ConferenceService>();
builder.Services.AddScoped<ParticipantService>();
builder.Services.AddScoped<RegistrationService>();
builder.Services.AddScoped<ReportService>();

await builder.Build().RunAsync();
