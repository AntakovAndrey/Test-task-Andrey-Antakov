using SharedModels.Models;

namespace DataProcessorService.Repositories.Interfaces;

public interface IModuleRepository
{
    public Task AddAsync(Module module);
}
