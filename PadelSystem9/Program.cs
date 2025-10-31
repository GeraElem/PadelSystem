using DataAccess;
using Gepeto9.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Professional;

var builder = WebApplication.CreateBuilder(args);

// Para controlar la session
builder.Services.AddDistributedMemoryCache(); // Usa la memoria para guardar la sesión
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Tiempo de expiración
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true; // Necesario para GDPR
});

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
DataAccess.Catcher.SetHttpContextAccessor(new HttpContextAccessor());
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
builder.Services.AddScoped<JWT>();
builder.Services.AddTransient<JWT>();
builder.Services.AddSingleton<JWT>();
builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BasePredeterminada")));
builder.Services.AddScoped<IMyDbContext, MyDbContext>();
//CatcherErrores.Catcher.Initialize(builder.Services.BuildServiceProvider().GetRequiredService<IHttpContextAccessor>());

var app = builder.Build();

// Configura la cultura global
var cultureInfo = new CultureInfo("es-AR");
cultureInfo.NumberFormat.NumberDecimalSeparator = ".";
cultureInfo.NumberFormat.CurrencyDecimalSeparator = ".";

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultureInfo),
    SupportedCultures = new List<CultureInfo> { cultureInfo },
    SupportedUICultures = new List<CultureInfo> { cultureInfo }
};

app.UseRequestLocalization(localizationOptions);

app.UseStaticFiles();

app.UseSession();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MyDbContext>();
    var algo = context.Database.GetDbConnection();
    Console.WriteLine("El DbContext fue configurado correctamente.");
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
