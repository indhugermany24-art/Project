namespace ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model.Profiles;

public class QDasMappingEntry
{
    public required string TargetKField { get; set; } // e.g. K1062
    public required string SourcePath { get; set; }   // e.g. SampleHeader.ToolReferences[0]
}