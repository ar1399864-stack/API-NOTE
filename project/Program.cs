using Microsoft.EntityFrameworkCore;
using project.Data;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// DbContext مع Connection String من appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS للفرونت
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Swagger Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
        c.RoutePrefix = string.Empty; // Swagger يفتح على /
    });
}

app.UseHttpsRedirection();

// CORS
app.UseCors("AllowAll");

app.UseAuthorization();

try
{
    app.MapControllers();
}
catch (System.Reflection.ReflectionTypeLoadException ex)
{
    // هذا الكود سيطبع لك أسماء الملفات الناقصة في نافذة الـ Debug
    foreach (var inner in ex.LoaderExceptions)
    {
        System.Diagnostics.Debug.WriteLine(inner?.Message);
    }
    throw;
}

app.Run();
