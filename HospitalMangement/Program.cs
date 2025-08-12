using HospitalMangement.Models;
using HospitalMangement.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<ReportService>();


// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<HospitalbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString
("Hospitalb")
));

//builder.Services.AddDbContext<HospitalDbContext>(
//    options => options.UseSqlServer(
//        builder.Configuration.GetConnectionString
//("Hospitalb")
//));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
