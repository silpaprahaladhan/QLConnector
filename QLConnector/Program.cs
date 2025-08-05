
using Microsoft.EntityFrameworkCore;
using QLConnector.Data;
using QLConnector.Repository;
using QLConnector.Service;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");



// Register DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
                     new MySqlServerVersion(new Version(8, 0, 36))));

builder.Services.AddScoped<ConnectorService>();
builder.Services.AddScoped<QueryStorageService>(); // ✅ Fix lifetime mismatch
//                                                   // ✅ Register singleton service
builder.Services.AddScoped<IQueryStorageRepository, QueryStorageRepository>();
//Add services to the container.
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
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();



app.MapGet("/", context =>
{
    context.Response.Redirect("/Database/Index");
    return Task.CompletedTask;
});

// Route setup
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Database}/{action=Index}/{id?}");

app.Run();
