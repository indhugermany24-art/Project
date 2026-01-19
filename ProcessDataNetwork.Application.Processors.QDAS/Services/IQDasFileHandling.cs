using ProcessDataNetwork.Application.Processors.QDAS.Transfer;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Models;

namespace ProcessDataNetwork.Application.Processors.QDAS.Services
{
    public interface IQDasFileHandling
    {
        Task<QDasTransferResult> SendDfqToCmmExportPath(string base64String, string equipment, string process);
        Task WriteOutputDataToFile(QDasRequestDto requestDto);
    }
}