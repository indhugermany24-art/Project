namespace ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Models;

public class QDasPartDto
{
    public required string PartNumber { get; set; }

    public IDictionary<string,string> PartFields { get; set; } = new Dictionary<string, string>();

    public IDictionary<string,string> SharedCharacteristicsFields { get; set; } = new Dictionary<string, string>();

    public IDictionary<string,string> SharedMeasurementFields { get; set; } = new Dictionary<string, string>();

    public IList<QDasCharacteristicDto> Characteristics { get; set; } = new List<QDasCharacteristicDto>();
}