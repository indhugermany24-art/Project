namespace ProcessDataNetwork.Application.Processors.QDAS.Models.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class QDasFieldAttribute : Attribute
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public bool IsRequired { get; set; } = false;

    public bool IsInternallyMapped { get; set; } = false;

    public bool IsCatalogField { get; set; } = false;

    public string InternalMDescription { get; set; } = string.Empty;
}