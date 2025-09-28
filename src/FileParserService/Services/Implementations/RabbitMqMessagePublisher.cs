using System.Text;
using System.Text.Json;
using FileParserService.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using SharedModels;
using SharedModels.Configurations;

namespace FileParserService.Services.Implementations;

public class RabbitMqMessagePublisher : IMessagePublisher
{
    private readonly ILogger<RabbitMqMessagePublisher> _logger;
    private readonly RabbitMqConfiguration _rabbitMqConfiguration;
    private readonly ConnectionFactory _connectionFactory;
    private IChannel _channel;

    public RabbitMqMessagePublisher(ILogger<RabbitMqMessagePublisher> logger, IOptions<RabbitMqConfiguration> config)
    {
        _logger = logger;
        _rabbitMqConfiguration = config.Value;
        _connectionFactory = new ConnectionFactory
        {
            HostName = _rabbitMqConfiguration.Host,
            Port = _rabbitMqConfiguration.Port,
            UserName = _rabbitMqConfiguration.Username,
            Password = _rabbitMqConfiguration.Password
        };
        _ = ConfigureConnectionAsync();
    }

    private async Task ConfigureConnectionAsync()
    {
        try
        {
            var connection = await _connectionFactory.CreateConnectionAsync();
            _channel = await connection.CreateChannelAsync();
            await _channel.ExchangeDeclareAsync(
                _rabbitMqConfiguration.ExchangeName, 
                ExchangeType.Direct, 
                durable: true);
            await _channel.QueueDeclareAsync(
                _rabbitMqConfiguration.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false);
            await _channel.QueueBindAsync(
                _rabbitMqConfiguration.QueueName,
                _rabbitMqConfiguration.ExchangeName,
                string.Empty);
            _logger.LogInformation($"RabbitMQ connected successfully host: {_rabbitMqConfiguration.Host} port: {_rabbitMqConfiguration.Port}.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RabbitMQ connection failed");
            throw;  
        }
    }
    
    public async Task PublishMessageAsync(ProcessingMessage message)
    {
        try
        {
            if (_channel == null)
            {
                throw new NullReferenceException("RabbitMQ channel is null");
            }
            var jsonMessage = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(jsonMessage);
            await _channel.BasicPublishAsync(
                exchange: _rabbitMqConfiguration.ExchangeName,
                routingKey: string.Empty,
                body: body
            );
            _logger.LogInformation($"RabbitMQ message published to {_rabbitMqConfiguration.QueueName}");
        }
        catch (NullReferenceException ex)
        {
            _logger.LogError(ex, "RabbitMQ connection failed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RabbitMQ publish message failed");
        }
    }
}
