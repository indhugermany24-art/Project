using ProcessDataNetwork.Application.Processors.QDAS.Models;

namespace ProcessDataNetwork.Application.Processors.QDAS.Conversion.Models;

public class QDasConversionResult
{
    public List<QDasPart> Parts { get; set; } = [];

    public List<string> Warnings { get; set; } = [];
}