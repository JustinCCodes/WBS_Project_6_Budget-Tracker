using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BudgetTracker.Blazor;
using BudgetTracker.Blazor.Infrastructure;
using BudgetTracker.Domain.Interfaces;
using BudgetTracker.Domain.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<TransactionService>();
builder.Services.AddScoped<IStorageService, BrowserStorageService>();
builder.Services.AddSingleton(TimeProvider.System);

await builder.Build().RunAsync();
