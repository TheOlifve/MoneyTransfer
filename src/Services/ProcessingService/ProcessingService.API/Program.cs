using Microsoft.EntityFrameworkCore;
using ProcessingService.Application.Interfaces;
using ProcessingService.Application.Services;
using ProcessingService.Infrastructure.BackgroundServices;
using ProcessingService.Infrastructure.Messaging;
using ProcessingService.Infrastructure.Persistence;
using ProcessingService.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection("RabbitMQ"));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IProcessingRepository, ProcessingRepository>();
builder.Services.AddScoped<TransferProcessor>();
builder.Services.AddSingleton<RabbitMqConnectionFactory>();
builder.Services.AddHostedService<ProcessingWorker>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await context.Database.MigrateAsync();
}

app.Run();
