using budgetAnalyst.Models;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllersWithViews();

// *************** DB configuration ******************

// get the connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("MySqlConnection");
// assign mariaDb version (select Version() in mysql)
var serverVersion = new MySqlServerVersion(new Version(12,0,2));

// SN - added for the in-memory db setup - this plus Models/BudgetAnalystDbContext.cs configures the in m emory DB
// builder.Services.AddDbContext<BudgetAnalystDbContext>(options => 
//     options.UseInMemoryDatabase("budgetAnalystDb")
// );

// SN - replaced the in-memory with a mysql connection - DbContextOptions
builder.Services.AddDbContext<BudgetAnalystDbContext>(DbContextOptions => 
    DbContextOptions.UseMySql(connectionString, serverVersion)
);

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
