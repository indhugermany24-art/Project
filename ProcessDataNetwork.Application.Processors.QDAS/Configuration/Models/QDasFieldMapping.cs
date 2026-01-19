using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Enums;

namespace ProcessDataNetwork.Application.Processors.QDAS.Configuration.Models;

public class QDasFieldMapping
{
    /// <summary>
    /// The internal field path, e.g., "PackageHeader.Site" or "SampleHeader.BatchReferences[0]"
    /// </summary>
    public string? SourcePath { get; set; } = string.Empty;

    /// <summary>
    /// The Q-DAS K-field to map to, e.g., "K1001", "K0006", etc.
    /// </summary>
    public string TargetKField { get; set; } = string.Empty;

    /// <summary>
    /// Whether this field is meant for Part, Characteristic, or Measurement scope.
    /// </summary>
    public QDasTargetScope TargetScope { get; set; }

    /// <summary>
    /// Use a fixed literal value instead of pulling from the model.
    /// </summary>
    public string? FixedValue { get; set; }

    /// <summary>
    /// Use a fixed literal value if pulling from the model gives no data.
    /// </summary>
    public string? FallbackValue  { get; set; }

    /// <summary>
    /// Optional description for frontend/debugging.
    /// </summary>
    public string? Description { get; set; }

    public bool IsCatalogValue { get; set; }

    public QDasFieldKind FieldKind { get; set; }
}