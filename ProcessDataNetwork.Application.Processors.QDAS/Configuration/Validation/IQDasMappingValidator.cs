using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Models;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model;

namespace ProcessDataNetwork.Application.Processors.QDAS.Configuration.Validation;

public interface IQDasMappingValidator
{
    /// <summary>
    /// Validates a mapping profile against known metadata.
    /// Returns a list of validation error messages.
    /// </summary>
    Task<List<string>> Validate(QDasMappingProfile profile, QDasMappingMetadata metadata);
}