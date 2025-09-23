using Neighbors.Brokers.Storages;
using Neighbors.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddTransient<StorageBroker>();
builder.Services.AddScoped<GraphService>();

var app = builder.Build();

app.MapControllerRoute(name: "def",
    pattern: "{controller=Graph}/{action=Index}/{id?}");

app.Run();
