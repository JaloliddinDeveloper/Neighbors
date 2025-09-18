using Neighbors.Brokers.Storages;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddTransient<StorageBroker>();

var app = builder.Build();

app.MapControllerRoute(name: "def",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
