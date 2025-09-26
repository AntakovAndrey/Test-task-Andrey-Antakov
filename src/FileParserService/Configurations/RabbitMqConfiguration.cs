namespace FileParserService.Configurations;

public class RabbitMqConfiguration
{
    public required string Host { get; set; }
    public required int Port { get; set; }
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required string QueueName { get; set; }
    public required string ExchangeName { get; set; }
}
