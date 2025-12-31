using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BlazorApp.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<BlackjackService>();

await builder.Build().RunAsync();
