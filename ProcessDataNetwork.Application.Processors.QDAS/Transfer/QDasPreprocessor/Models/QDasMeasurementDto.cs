namespace ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Models;

public class QDasMeasurementDto
{
    public required string Value { get; set; }

    public IDictionary<string,string> MeasurementFields { get; set; } = new Dictionary<string, string>();
}