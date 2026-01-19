namespace ProcessDataNetwork.Application.Processors.QDAS.Configuration.Models;

public class QDasMappingProfile
{
    /// <summary>
    /// Which fields define a unique Q-DAS part (e.g., Site + Process + Batch).
    /// </summary>
    public List<string> PartGroupingKeys { get; set; } = [];

    /// <summary>
    /// Field mappings for this configuration.
    /// </summary>
    public List<QDasFieldMapping> Mappings { get; set; } = [];
}