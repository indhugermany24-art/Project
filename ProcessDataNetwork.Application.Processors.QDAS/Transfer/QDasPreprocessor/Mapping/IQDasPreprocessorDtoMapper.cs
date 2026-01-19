using ProcessDataNetwork.Application.Processors.QDAS.Conversion.Models;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Models;

namespace ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Mapping;

public interface IQDasPreprocessorDtoMapper
{
    public QDasRequestDto Map(QDasConversionResult conversion);
}