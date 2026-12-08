using Microsoft.EntityFrameworkCore;
using TaskService.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// OpenAPI + Endpoints Explorer لظهور نقاط النهاية في Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();


builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "TaskService.API v1");
        // اختياري: لجعل Swagger يفتح مباشرة على المسار الجذري
        // options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.Run();