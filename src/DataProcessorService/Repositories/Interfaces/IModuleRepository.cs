using System.Reflection;

namespace DataProcessorService.Repositories.Interfaces;

public interface IModuleRepository
{
    public Task AddAsync(Module module);
    public Task UpdateAsync(Module module);
    public Task<Module?> GetModuleAsync(string moduleCategoryId);
}
