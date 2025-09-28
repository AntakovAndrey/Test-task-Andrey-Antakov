using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DataProcessorService.Services.Implementations;

public class DataProcessorService : BackgroundService
{
    private readonly ILogger<DataProcessorService> _logger;
    private readonly RabbitMqMessageConsumer _messageConsumer;

    public DataProcessorService(ILogger<DataProcessorService> logger, RabbitMqMessageConsumer consumer)
    {
        _logger = logger;
        _messageConsumer = consumer;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("DataProcessorService is starting.");
        try
        {
            await _messageConsumer.StartConsumingAsync(stoppingToken);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Data Processing Service stopping");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Data Processing Service");
        }
        finally
        {
            _logger.LogInformation("Data Processing Service stopped");
        }
    }
}
