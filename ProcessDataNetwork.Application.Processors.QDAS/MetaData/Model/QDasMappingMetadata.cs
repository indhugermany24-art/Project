using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model.Profiles;

namespace ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model;

public class QDasMappingMetadata
{
    /// <summary>
    /// All available source paths that can be selected by the user.
    /// </summary>
    public List<QDasSourceFieldInfo> AllSourceFields { get; set; } = [];

    /// <summary>
    /// All known K-fields that can be mapped to.
    /// </summary>
    public List<QDasTargetFieldInfo> AllTargetFields { get; set; } = [];

    /// <summary>
    /// List of K-fields that are required in a valid mapping profile (e.g., K1001, K2002, K0001).
    /// </summary>
    public List<QDasTargetFieldInfo> RequiredTargetFields { get; set; } = [];

    /// <summary>
    /// Fields that are always auto-mapped by the converter logic (hardcoded rules), shown to the user for transparency.
    /// </summary>
    public List<QDasTargetFieldInfo> InternalMappedTargetFields { get; set; } = [];

    /// <summary>
    /// Gets the default profile target fields that are always included in a new mapping profile.
    /// </summary>
    public List<QDasTargetFieldInfo> DefaultProfileTargetFields { get; set; } = [];

    /// <summary>
    /// Fields that are catalog fields and must be set up in QDAS before they can be used.
    /// </summary>
    public List<QDasTargetFieldInfo> CatalogTargetFields { get; set; } = [];

    /// <summary>
    /// Profile templates that can be used to create new mapping profiles.
    /// </summary>
    public List<QDasMappingProfileTemplate> ProfileTemplates { get; set; } = [];
}