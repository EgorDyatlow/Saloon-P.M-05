using Lab3.Auth.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IAuthService, AuthService>();

var app = builder.Build();

var indexHtmlPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "index.html");

app.UseHttpsRedirection();
app.UseStaticFiles();

// Явная главная: надёжнее, чем только DefaultFiles (часто даёт 404 вместе с API)
app.MapGet("/", () =>
    File.Exists(indexHtmlPath)
        ? Results.File(indexHtmlPath, "text/html")
        : Results.NotFound("wwwroot/index.html не найден"));

app.MapControllers();

await app.RunAsync();
