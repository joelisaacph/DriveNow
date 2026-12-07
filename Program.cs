using DriveNow.Components;
using DriveNow.Authentication;
using DriveNow.Services;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<DriveNowAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<DriveNowAuthStateProvider>());
builder.Services.AddSingleton<CustomerAccountStore>();
builder.Services.AddScoped<AuthService>();

builder.Services.AddHttpClient<CarService>(client =>
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:CarsUrl"]!));
builder.Services.AddHttpClient<BookingService>(client =>
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BookingsUrl"]!));
builder.Services.AddHttpClient<LocationService>(client =>
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:LocationsUrl"]!));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
