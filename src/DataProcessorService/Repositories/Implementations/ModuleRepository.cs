using DataProcessorService.Repositories.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using SharedModels.Models;

namespace DataProcessorService.Repositories.Implementations;

public class ModuleRepository : IModuleRepository
{
    private readonly SqliteConnection _connection;
    private readonly ILogger<ModuleRepository> _logger;

    public ModuleRepository(ILogger<ModuleRepository> logger)
    {
        _connection = new SqliteConnection("Data Source=D:\\repos\\Test-task-Andrey-Antakov\\src\\DataProcessorService\\1.db");
        
        _logger = logger;
    }

    public async Task AddAsync(Module module)
    {
        await _connection.OpenAsync();
        await using var command = _connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Module (ModuleCategoryId, ModuleState) VALUES 
            ($ModuleCategoryId, $ModuleState)
            ON CONFLICT (ModuleCategoryId) DO 
            UPDATE SET ModuleState=$ModuleState
            WHERE ModuleCategoryId = $ModuleCategoryId
        """;
        command.Parameters.AddWithValue("$ModuleCategoryId", module.ModuleCategoryId);
        command.Parameters.AddWithValue("$ModuleState", module.ModuleState);
        try
        {
            await command.ExecuteNonQueryAsync();

        }
        catch (Exception e)
        {
            _logger.LogError(e.Message);
        }
        finally
        {
            await _connection.CloseAsync();
        }
    }

    public async Task AddAsync(System.Reflection.Module module)
    {
        throw new NotImplementedException();
    }
}
