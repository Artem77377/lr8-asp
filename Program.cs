var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=ShowProduct}");

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/version", () => Results.Ok(new { app = "lr8 ASP", version = "1.0.0" }));

app.Run();
