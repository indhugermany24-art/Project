using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Models;
using ProcessDataNetwork.Application.Processors.QDAS.Conversion.Models;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model;
using ProcessDataNetwork.Core.Package;

namespace ProcessDataNetwork.Application.Processors.QDAS.Conversion;

public interface IQDasConverter
{
    /// <summary>
    /// Converts the provided data package using the given mapping profile and metadata.
    /// </summary>
    Task<QDasConversionResult> Convert(
        Package package,
        QDasMappingProfile profile,
        QDasMappingMetadata metadata);
}