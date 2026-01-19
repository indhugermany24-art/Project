namespace ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model.Profiles;

public class QDasMappingProfileTemplate
{
    public required string Name { get; set; }
    public required string Description { get; set; }

    /// <summary>
    /// Each mapping defines the user-selected source for a given K-field.
    /// </summary>
    public List<QDasMappingEntry> Mappings { get; set; } = [];
}