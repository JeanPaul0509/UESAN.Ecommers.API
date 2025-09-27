using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UESAN.Ecommers.CORE.Core.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var _configuration = builder.Configuration;
var connectionString = _configuration.GetConnectionString("DevConnection");
builder.Services.AddDbContext<StoreDbContext>(
    Options => Options.UseSqlServer(connectionString));

//build Services with Mysql

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
