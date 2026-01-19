using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Enums;

namespace ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model;

public class QDasSourceFieldInfo
{
    public QDasSourceFieldInfo(string path, string label, QDasSourceScope targetScope)
    {
        Path = path;
        Label = label;
        SourceScope = targetScope;
    }

    public string Path { get; set; } = string.Empty;        // e.g., PackageHeader.Site or SampleHeader.BatchReferences[0]
    public string Label { get; set; } = string.Empty;       // e.g., Site (Package)
    public QDasSourceScope SourceScope { get; set; }        // PackageHeader or SampleHeader
}