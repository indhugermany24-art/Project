using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Models;

namespace ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Validation;

public interface IQDasPreprocessorValidator
{
    Task<string[]> ValidateRequestDto(QDasRequestDto requestDto);
}