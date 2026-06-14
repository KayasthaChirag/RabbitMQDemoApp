using MassTransit;
using WorkerService;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "MassTransit Order Processor";
});

// 2. Configure MassTransit
builder.Services.AddMassTransit(x =>
{
    // Register your consumer
    x.AddConsumer<SubmitOrderConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "ChiragDemo", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        // Automatically create queues and bindings based on the consumers registered above
        cfg.ConfigureEndpoints(context);
    });
});

var host = builder.Build();
host.Run();
