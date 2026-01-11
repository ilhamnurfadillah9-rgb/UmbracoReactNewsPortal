WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.CreateUmbracoBuilder()
    .AddBackOffice()
    .AddWebsite()
    .AddDeliveryApi()
    .AddComposers()
    .Build();

// --- TAMBAHKAN INI (Bagian 1: Daftarkan Izin) ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("IzinReact", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
// -----------------------------------------------

builder.Services.AddScoped<CompanyNewsPortal.Services.INewsService, CompanyNewsPortal.Services.NewsService>();

WebApplication app = builder.Build();

// --- TAMBAHKAN INI (Bagian 2: Aktifkan Izin) ---
app.UseCors("IzinReact");
// -----------------------------------------------

await app.BootUmbracoAsync();

app.UseUmbraco()
    .WithMiddleware(u =>
    {
        u.UseBackOffice();
        u.UseWebsite();
    })
    .WithEndpoints(u =>
    {
        u.UseInstallerEndpoints();
        u.UseBackOfficeEndpoints();
        u.UseWebsiteEndpoints();
    });

await app.RunAsync();