namespace ProcessDataNetwork.Application.Processors.QDAS.Transfer;

public class QDasTransferResult
{
    public bool Success { get; set; }
    public List<string> Errors { get; set; } = [];
}