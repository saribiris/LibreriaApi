using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenLibraryMvc.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuration
builder.Services.AddControllersWithViews();

// Register typed HttpClient using base address from appsettings
builder.Services.AddHttpClient<IOpenLibraryClient, OpenLibraryClient>(client =>
{
    var baseUrl = builder.Configuration["OpenLibrary:BaseUrl"] ?? "https://openlibrary.org/";
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}"
);

app.Run();
