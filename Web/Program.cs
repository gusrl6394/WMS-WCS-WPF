using Microsoft.EntityFrameworkCore;
using Web.Models;
using Web.Repository;
using Web.Service;

var builder = WebApplication.CreateBuilder(args);

// 1. DB Context 등록
var connectionString = "Host=localhost;Database=api;Username=dev;Password=root";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// 2. Domain Service 등록 (DI)
builder.Services.AddScoped<IJobService, JobService>();
//builder.Services.AddScoped<ICommandService, CommandService>();
builder.Services.AddScoped<CommandService>();

// 3. Controller 등록
builder.Services.AddControllers();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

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

// Controller 경로 매핑
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
