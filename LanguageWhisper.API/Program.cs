using LanguageWhisper.Application.Interfaces;
using LanguageWhisper.Application.Services;
using LanguageWhisper.Infrastructure.Data;
using LanguageWhisper.Infrastructure.Repositories;
using LanguageWhisper.Infrastructure.Services;
using LanguageWhisper.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITaskRepository, EfTaskRepository>();
builder.Services.AddScoped<IStudentRepository, EfStudentRepository>();
builder.Services.AddScoped<IClassRepository, EfClassRepository>();
builder.Services.AddScoped<ITeacherRepository, EfTeacherRepository>();
builder.Services.AddScoped<TeacherService>();
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<ClassService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<PronunciationAnalyzer>();

builder.Services.AddScoped<IWhisperService>(sp =>
{
    var httpClient = sp.GetRequiredService<HttpClient>();
    var config = sp.GetRequiredService<IConfiguration>();
    var apiKey = config["Whisper:ApiKey"] ?? string.Empty;
    return new WhisperService(httpClient, apiKey);
});

builder.Services.AddHttpClient();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(24);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAuthentication("SessionAuth")
    .AddCookie("SessionAuth", options =>
    {
        options.LoginPath = "/SingView/Sing";
        options.AccessDeniedPath = "/SingView/Sing";
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=SingView}/{action=Sing}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        await DbInitializer.SeedAsync(context);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogWarning(ex, "Database initialization skipped (database may not exist yet)");
    }
}

app.Run();
