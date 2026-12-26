using Infoway.ShoeWorld.Dal;
using Infoway.ShoeWorld.Models;
using Infoway.ShoeWorld.Repository;
using Infoway.ShoeWorld.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration
    .GetConnectionString("ShoeWorldConStr");

if (string.IsNullOrEmpty(connectionString))
{
    throw new Exception("Connection string not found!");
}

builder.Services.AddDbContext<ShoeWorldDbContext>(options =>
{
    options.UseMySQL(connectionString);
});


//Repository Registrations
builder.Services.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
//Services Registrations
builder.Services.AddScoped<CategoriesService>();
//Repository Registrations
builder.Services.AddScoped<ICommonRepository<Product>, CommonRepository<Product>>();
//Services Registrations
builder.Services.AddScoped<ProductsService>();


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

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
