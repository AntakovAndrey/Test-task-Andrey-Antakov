namespace FileParserService.Services.Interfaces;

public interface IFileMonitor
{
    public Task<List<string>> GetFilesAsync(string path);
}
