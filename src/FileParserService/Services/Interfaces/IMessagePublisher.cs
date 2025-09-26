using FileParserService.Models;

namespace FileParserService.Services.Interfaces;

public interface IMessagePublisher
{
    public Task PublishMessageAsync(ProcessingMessage message);
}
