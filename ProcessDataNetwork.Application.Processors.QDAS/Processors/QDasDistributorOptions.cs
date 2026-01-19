using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Models;
using ProcessDataNetwork.Application.Processors.QDAS.Enums;
using ProcessDataNetwork.Core.Processors;

namespace ProcessDataNetwork.Application.Processors.QDAS.Processors;

public class QDasDistributorOptions : BaseProcessorOptions
{
    public QdasDistributorRunMode QdasDistributorRunMode { get; set; } = QdasDistributorRunMode.QDAS;

    public QDasMappingProfile MappingProfile { get; set; } = new();
}