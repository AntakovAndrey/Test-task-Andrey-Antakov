namespace DataProcessorService.Services.Interfaces;

public interface IRabbitMqConsumer
{
    public Task StartConsumingAsync(CancellationToken cancellationToken);
}
