using Contracts.EventBus;
using Microsoft.EntityFrameworkCore;
using RideService.Application.Rides.Commands.CreateRide;
using RideService.Application.Rides.Queries.GetRideById;
using RideService.Domain.Repository;
using RideService.Infra.Data;
using RideService.Infra.EventBus;
using RideService.Infra.Repository;
using MassTransit;
using RideService.API.Consumer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IRideRepository, RideRepository>();

builder.Services.AddScoped<IEventBus, MassTransitEventBus>();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(GetRideByIdQueryHandler).Assembly);
});

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(
        typeof(RequestRideCommandHandler).Assembly);
});

builder.Services.AddDbContext<RideDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("RideDbContext")));

builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddSwaggerGen();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumersFromNamespaceContaining<RideAcceptedConsumer>();

    x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("Ride", false));

    x.UsingRabbitMq((context, cfg) =>
    {
        

        cfg.Host(builder.Configuration["RabbitMq:Host"], "/", host =>
        {
            host.Username(builder.Configuration.GetValue("RabbitMq:Username", "guest"));
            host.Password(builder.Configuration.GetValue("RabbitMq:Password", "guest"));
        });

        cfg.ConfigureEndpoints(context);

        

    });

});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ride Api");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
