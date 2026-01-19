using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Enums;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model.Enums;

namespace ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model;

public class QDasTargetFieldInfo
{
    public QDasTargetFieldInfo(
        string kField,
        string qDasDescription,
        QDasTargetScope targetScope,
        KFieldValueType valueType,
        bool isRequired = false,
        bool isCatalogField = false,
        bool isInternallyMapped = false,
        string? internalDescription = null)
    {
        KField = kField;
        QDasDescription = qDasDescription;
        TargetScope = targetScope;
        ValueType = valueType;
        IsCatalogField = isCatalogField;
        IsRequired = isRequired;
        IsInternallyMapped = isInternallyMapped;
        InternalDescription = internalDescription ?? string.Empty;
    }

    public string KField { get; set; } = string.Empty; // e.g., K1001
    public string QDasDescription { get; set; } = string.Empty; // e.g., Part number
    public QDasTargetScope TargetScope { get; set; } // Part, Characteristic, Measurement

    public KFieldValueType ValueType { get; set; }
    public bool IsCatalogField { get; set; } // Indicates if the field is a catalog field and must be setup in QDAS before

    public bool IsInternallyMapped { get; set; } = false; // Indicates if the field is mapped internally within the system

    public string InternalDescription { get; set; } = string.Empty; // Description of the internal mapping if applicable
    public bool IsRequired { get; set; } // Indicates if the field is required in a valid mapping profile
}