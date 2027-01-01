using EstatePlanningVillage.Data;
using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using EstatePlanningVillage.DTOs;
using EstatePlanningVillage.Models;
using EstatePlanningVillage.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add AutoMapper
builder.Services.AddAutoMapper(o =>
{
    o.CreateMap<VillaCreateDTO, Villa>();
    o.CreateMap<UpdateVillaDTO, Villa>();
    o.CreateMap<Villa, VillaDTO>();
    o.CreateMap<VillaDTO, UpdateVillaDTO>();
    o.CreateMap<UserDTO, User>();
});

// Add services for dependency injection
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

await SeedDataAsync(app);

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

// Automatically seed the database with any pending migrations and data
static async Task SeedDataAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();

    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    await dbContext.Database.MigrateAsync();
}