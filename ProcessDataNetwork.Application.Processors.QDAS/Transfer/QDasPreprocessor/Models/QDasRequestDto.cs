namespace ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Models;

public class QDasRequestDto
{
    public IList<QDasPartDto> Parts { get; set; } = new List<QDasPartDto>();
}