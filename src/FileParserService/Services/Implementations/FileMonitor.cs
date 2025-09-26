using System.Xml.Serialization;
using FileParserService.Configurations;
using FileParserService.Models;
using FileParserService.Services.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SharedModels;

namespace FileParserService.Services.Implementations;

public class FileMonitor : BackgroundService, IFileMonitor
{
    private readonly IFileParser _fileParser;
    private readonly ILogger<FileMonitor> _logger;
    private readonly FileParserConfiguration _fileParserConfiguration;

    public FileMonitor(IFileParser fileParser, 
        ILogger<FileMonitor> logger,
        IOptions<FileParserConfiguration> fileParserConfiguration)
    {
        _fileParser = fileParser;
        _logger = logger;
        _fileParserConfiguration = fileParserConfiguration.Value;
    }
    
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var files = await GetFilesAsync(_fileParserConfiguration.InputPath);
            var tasks = files.Select(async file =>
            {
                var fileParseResult = await _fileParser.ParseXmlFile(file);
            });
            await Task.WhenAll(tasks);
            await Task.Delay(_fileParserConfiguration.Timeout, stoppingToken);
        }
    }

    public async Task<List<string>> GetFilesAsync(string path)
    {
        var files = Directory.GetFiles(path);
        return files.ToList();
    }
}
