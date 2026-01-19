using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model;

namespace ProcessDataNetwork.Application.Processors.QDAS.MetaData;

public interface IQDasMappingMetadataProvider
{
    Task<QDasMappingMetadata> GetMetadata();
}