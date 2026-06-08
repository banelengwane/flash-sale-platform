using MassTransit;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guess");
        });
    });
});

builder.Services.AddControllers();
var app = builder.Builder();
app.MapControllers();
app.Run();