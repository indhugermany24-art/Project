namespace ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Models;

public class QDasResponseDto
{
    public bool IsSuccess { get; set; }

    public bool IsFailure { get; set; }

    public IList<ErrorDto> Errors { get; set; } = new List<ErrorDto>();

    public IDictionary<string, string> PartDfqFilesBase64 { get; set; } = new Dictionary<string, string>();
}