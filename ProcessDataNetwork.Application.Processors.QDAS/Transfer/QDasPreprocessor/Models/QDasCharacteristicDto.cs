namespace ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Models;

public class QDasCharacteristicDto
{
    public required string CharacteristicTitle { get; set; }

    public IDictionary<string,string> CharacteristicFields { get; set; } = new Dictionary<string, string>();

    public IDictionary<string,string> SharedMeasurementFields { get; set; } = new Dictionary<string, string>();

    public IList<QDasMeasurementDto> Measurement { get; set; } = new List<QDasMeasurementDto>();
}