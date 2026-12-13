using MassTransit;
using OperationWorker.Tracks.Consumers;
using OperationWorker.Tracks.Extensions;
using Shared;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .ConfigureSettings(builder.Configuration)
    .AddObjectStorage()
    .AddTracksServices();

builder.Services
    .AddOptions<RabbitMqTransportOptions>()
    .BindConfiguration(Constants.RabbitMq.ConfigSectionPath);

builder.Services.AddMassTransit(config =>
{
    config.AddConsumer<UploadTrackConsumer>();
    config.AddConsumer<DeleteTrackConsumer>();

    config.UsingRabbitMq((context, cfg) =>
    {
        cfg.ReceiveEndpoint("upload-track", e =>
        {
            e.UseInMemoryOutbox(context);
            e.ConfigureConsumer<UploadTrackConsumer>(context);
        });

        cfg.ReceiveEndpoint("delete-track", e =>
        {
            e.UseInMemoryOutbox(context);
            e.ConfigureConsumer<DeleteTrackConsumer>(context);
        });
    });
});

var host = builder.Build();
await host.RunAsync();
