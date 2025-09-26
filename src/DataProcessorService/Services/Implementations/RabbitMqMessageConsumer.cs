using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SharedModels;
using SharedModels.Configurations;

namespace DataProcessorService.Services.Implementations;

public class RabbitMqMessageConsumer
{
    private readonly RabbitMqConfiguration _rabbitMqConfiguration;
    private readonly ConnectionFactory _connectionFactory;
    private IChannel _channel;
    private readonly ILogger<RabbitMqMessageConsumer> _logger;
    private AsyncEventingBasicConsumer _consumer;

    public RabbitMqMessageConsumer(
        IOptions<RabbitMqConfiguration> rabbitMqConfiguration, 
        ILogger<RabbitMqMessageConsumer> logger)
    {
        _rabbitMqConfiguration = rabbitMqConfiguration.Value;
        _logger = logger;
        _connectionFactory = new ConnectionFactory
        {
            HostName = _rabbitMqConfiguration.Host,
            Port = _rabbitMqConfiguration.Port,
            UserName = _rabbitMqConfiguration.Username,
            Password = _rabbitMqConfiguration.Password
        };
        ConfigureConnection();
    }

    private Task ConsumerOnReceivedAsync(object sender, BasicDeliverEventArgs eventArgs)
    {
        var body = eventArgs.Body.ToArray();
        var jsonMessage = Encoding.UTF8.GetString(body);
        var message = JsonSerializer.Deserialize(jsonMessage,typeof(ProcessingMessage)) as ProcessingMessage;
        _logger.LogInformation($"Received message: {message.Id}");
        return Task.CompletedTask;
    }

    private void ConfigureConnection()
    {
        try
        {
            var connection = _connectionFactory.CreateConnectionAsync().Result;
            _channel = connection.CreateChannelAsync().Result;
            _channel.ExchangeDeclareAsync(
                _rabbitMqConfiguration.ExchangeName, 
                ExchangeType.Direct, 
                durable: true);
            _channel.QueueDeclareAsync(
                _rabbitMqConfiguration.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false);
            _channel.QueueBindAsync(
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
    
    public async Task StartConsumingAsync(CancellationToken cancellationToken)
    {
        _consumer = new AsyncEventingBasicConsumer(_channel);
        _consumer.ReceivedAsync += ConsumerOnReceivedAsync;    
        await _channel.BasicConsumeAsync(
            queue: _rabbitMqConfiguration.QueueName,
            autoAck: false,
            consumer: _consumer);
        
        _logger.LogInformation("Started consuming messages from queue: {QueueName}", _rabbitMqConfiguration.QueueName);
    }

}
