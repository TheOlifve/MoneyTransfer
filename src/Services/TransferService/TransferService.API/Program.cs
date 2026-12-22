using Microsoft.EntityFrameworkCore;
using TransferService.API.Endpoints;
using TransferService.Application.Interfaces;
using TransferService.Infrastructure.BackgroundServices;
using TransferService.Infrastructure.Messaging;
using TransferService.Infrastructure.Persistence;
using TransferService.Infrastructure.Persistence.Repositories;
using TransferService.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHostedService<OutboxWorker>();
//builder.Services.AddHostedService<TransferResultConsumer>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection("RabbitMQ"));

builder.Services.AddScoped<ITransferRepository, TransferRepository>();
builder.Services.AddScoped<IOutboxRepository, OutboxRepository>();
builder.Services.AddScoped<IOutboxProcessor, OutboxProcessor>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<ITransferService, TransferService.Application.Services.TransferService>();

builder.Services.AddSingleton<RabbitMqConnectionFactory>();
builder.Services.AddSingleton<RabbitMqInitializer>();
builder.Services.AddScoped<IMessagePublisher, RabbitMqPublisher>();
builder.Services.AddSingleton<IConnectionManager, RabbitMqConnectionManager>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

var initializer = app.Services.GetRequiredService<RabbitMqInitializer>();

await initializer.InitializeAsync();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapTransferEndpoints();

app.Run();