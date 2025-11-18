using PhotoGalleryAPI.Data;
using PhotoGalleryAPI.Repositories;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Find the connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Register the PhotoGalleryContext service for DI (Register the Dbcontext)
builder.Services.AddDbContext<PhotoGalleryContext>(options =>
    options.UseSqlServer(connectionString));

// Register the Repository for Dependency Injection
// When a class requests IPhotoRepository, the system gives it PhotoRepository
builder.Services.AddScoped<IPhotoRepository, PhotoRepository>(); 

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
