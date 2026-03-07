using AutoMapper;
using GreenWaveAPI.Application.Features.Traffic.Commands;
using GreenWaveAPI.Application.Interfaces;
using GreenWaveAPI.Infrastructure.Services;
using GreenWaveAPI.Mapper.AutoMapper;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// AutoMapper
builder.Services.AddAutoMapper(typeof(TrafficMappingProfile));

// MediatR
builder.Services.AddMediatR(typeof(CreateTrafficCommandRequest).Assembly);

builder.Services.AddHttpClient<ISumoService, SumoService>();


// Dependency Injection
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<ISumoService, SumoService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

//budur evde deneme için
// app.Run("http://0.0.0.0:5185");
