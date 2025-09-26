using SharedModels.Models;

namespace SharedModels;

public class ProcessingMessage
{
    public required Guid Id { get; set; }
    public required InstrumentStatus InstrumentStatus { get; set; }
}
