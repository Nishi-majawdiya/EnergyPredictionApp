using Microsoft.EntityFrameworkCore;
using EnergyPredictionApp.Data;
using EnergyPredictionApp.Services; // ✅ MLService namespace (important)

var builder = WebApplication.CreateBuilder(args);

// ✅ MVC (Views + Controllers)
builder.Services.AddControllersWithViews();

builder.Services.AddSession();

// ✅ Swagger (only for development)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ Database Connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✅ ML Service
builder.Services.AddSingleton<MLService>();

var app = builder.Build();

// ✅ Auto-create folders
Directory.CreateDirectory("UploadedFiles");
Directory.CreateDirectory("MLModels");

// ✅ Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // ✅ VERY IMPORTANT for CSS/JS
app.UseRouting();
app.UseAuthorization();
app.UseSession();

// ✅ Default Route → Login Page
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// ✅ Force redirect root → Login (extra safety)
app.MapGet("/", context =>
{
    context.Response.Redirect("/Account/Login");
    return Task.CompletedTask;
});

app.Run();