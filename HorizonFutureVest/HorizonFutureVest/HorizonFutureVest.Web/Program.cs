using HorizonFutureVest.Persistence;
using Microsoft.EntityFrameworkCore;
using HorizonFutureVest.Application.Interfaces;
using HorizonFutureVest.Infrastructure.Services;
using HorizonFutureVest.Infrastructure.Repositories;
using HorizonFutureVest.Web.Mappings;

var builder = WebApplication.CreateBuilder(args);


// AutoMapper
//builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MappingProfile>();
});

// Inyeccion de dependencias
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<CountryService>();
//registra el servicio
builder.Services.AddScoped<MacroIndicatorService>();
builder.Services.AddScoped<CountryIndicatorService>();
builder.Services.AddScoped<ReturnRateConfigService>();
builder.Services.AddScoped<SimulationService>();





// Add services to the container.
builder.Services.AddControllersWithViews();

// DbContext
var conn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(conn));

// Build and configure
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.MapDefaultControllerRoute();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    DataSeeder.Seed(db);
}
app.Run();

