using RollService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using RollService.Core.Interfaces;
using RollService.Infrastructure.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddSingleton<DapperDbContext>();
builder.Services.AddScoped<IRollRepository, RollRepository>();
builder.Services.AddScoped<IDapperRollRepository, DapperRollRepository>();
builder.Services.AddScoped<IRollService, RollService.Infrastructure.Services.RollService>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddLogging();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

if (!app.Environment.IsEnvironment("Testing")) 
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.MapControllers();

app.Run();

public partial class Program { }