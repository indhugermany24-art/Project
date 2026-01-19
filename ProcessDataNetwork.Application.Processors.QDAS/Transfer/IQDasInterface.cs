using ProcessDataNetwork.Application.Processors.QDAS.Conversion.Models;
using ProcessDataNetwork.Application.Processors.QDAS.Enums;

namespace ProcessDataNetwork.Application.Processors.QDAS.Transfer;

public interface IQDasInterface
{
    Task<QDasTransferResult> Push(QDasConversionResult result, string equipment, string process, QdasDistributorRunMode qdasDistributorRunMode = QdasDistributorRunMode.QDAS);

    Task<QDasTransferResult> GetDfqFile(QDasConversionResult result);
}