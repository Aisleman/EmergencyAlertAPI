using EmergencyAlertAPI.Models;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using EmergencyAlertAPI.Services;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("EmergencyAlerts") ?? "Data Source=EmergencyAlerts.db";

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSqlite<EmergencyAlertContext>(connectionString);
builder.Services.AddScoped<PasswordService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();