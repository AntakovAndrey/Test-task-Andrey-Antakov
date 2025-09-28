using FileParserService.Services.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SharedModels;
using SharedModels.Configurations;

namespace FileParserService.Services.Implementations;

public class FileMonitor : BackgroundService
{
    private readonly IFileParser _fileParser;
    private readonly ILogger<FileMonitor> _logger;
    private readonly FileParserConfiguration _fileParserConfiguration;
    private readonly IMessagePublisher _messagePublisher;

    public FileMonitor(IFileParser fileParser, 
        IMessagePublisher messagePublisher,
        ILogger<FileMonitor> logger,
        IOptions<FileParserConfiguration> fileParserConfiguration)
    {
        _fileParser = fileParser;
        _messagePublisher = messagePublisher;
        _logger = logger;
        _fileParserConfiguration = fileParserConfiguration.Value;
    }
    
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var files = Directory.GetFiles(_fileParserConfiguration.InputPath);
            var tasks = files.Select(async file =>
            {
                try
                {
                    var fileParseResult = _fileParser.ParseXmlFile(file);
                    _logger.LogInformation($"File parsed: {file}");
                    var processingMessage = new ProcessingMessage
                    {
                        Id = Guid.NewGuid(),
                        InstrumentStatus = fileParseResult
                    };
                    await _messagePublisher.PublishMessageAsync(processingMessage);
                }
                catch (Exception e)
                {
                    _logger.LogError(e, e.Message);
                    throw;
                }
            });
            await Task.WhenAll(tasks);
            await Task.Delay(_fileParserConfiguration.Timeout, stoppingToken);
        }
    }
}
