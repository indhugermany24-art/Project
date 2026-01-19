using System.Globalization;
using System.Reflection;
using Microsoft.Extensions.Logging;
using ProcessDataNetwork.Application.Processors.QDAS.Conversion.Models;
using ProcessDataNetwork.Application.Processors.QDAS.Models.Attributes;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Models;

namespace ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Mapping;

public class DefaultPreprocessorIqDasPreprocessorDtoMapper(ILogger<DefaultPreprocessorIqDasPreprocessorDtoMapper> logger)
    : IQDasPreprocessorDtoMapper
{
    private const string DefaultPartNumber = "-NA-";
    private const string DefaultCharacteristicsNumber = "-NA-";
    private const string DefaultValue = "0";

    public QDasRequestDto Map(QDasConversionResult conversion)
    {
        logger.LogDebug("Starting QDAS mapping for {PartCount} parts", conversion.Parts.Count);
        var dto = new QDasRequestDto();

        foreach (var part in conversion.Parts)
        {
            logger.LogDebug("Mapping part: {PartNumber}", part.Number);
            var partDto = new QDasPartDto
            {
                PartNumber = !string.IsNullOrWhiteSpace(part.Number) ? part.Number : DefaultPartNumber,
                PartFields = ExtractQDasFields(part, nameof(part.Number)),
            };

            var allCharacteristicFields = new List<IDictionary<string, string>>();
            var allMeasurementFieldsPerPart = new List<IDictionary<string, string>>();

            foreach (var characteristic in part.Characteristics)
            {
                logger.LogDebug("Mapping characteristic: {CharacteristicNumber}", characteristic.Number);
                var characteristicFields = ExtractQDasFields(
                    characteristic,
                    nameof(characteristic.Number));
                allCharacteristicFields.Add(characteristicFields);

                var characteristicDto = new QDasCharacteristicDto
                {
                    CharacteristicTitle = !string.IsNullOrWhiteSpace(characteristic.Number)
                        ? characteristic.Number
                        : DefaultCharacteristicsNumber,
                    CharacteristicFields = new Dictionary<string, string>(),
                };

                var allMeasurementFields = new List<IDictionary<string, string>>();

                foreach (var measurement in characteristic.Measurements)
                {
                    logger.LogDebug("Mapping measurement: Value={Value}", measurement.Value);
                    var measurementFields = ExtractQDasFields(measurement, nameof(measurement.Value));
                    allMeasurementFields.Add(measurementFields);
                    allMeasurementFieldsPerPart.Add(measurementFields);

                    var measurementDto = new QDasMeasurementDto
                    {
                        Value = measurement.Value?.ToString(CultureInfo.InvariantCulture) ?? DefaultValue,
                        MeasurementFields = new Dictionary<string, string>(),
                    };

                    characteristicDto.Measurement.Add(measurementDto);
                }

                var sharedPerCharacteristic = ExtractSharedFields(allMeasurementFields);
                logger.LogDebug("Shared fields for characteristic {CharacteristicNumber}: {Keys}", characteristic.Number, string.Join(", ", sharedPerCharacteristic.Keys));
                characteristicDto.SharedMeasurementFields = sharedPerCharacteristic;

                for (var i = 0; i < characteristicDto.Measurement.Count; i++)
                {
                    var fields = ExtractQDasFields(characteristic.Measurements[i], nameof(QDasMeasurementDto.Value));
                    foreach (var sharedKey in sharedPerCharacteristic.Keys)
                        fields.Remove(sharedKey);
                    characteristicDto.Measurement[i].MeasurementFields = fields;
                }

                characteristicDto.CharacteristicFields = characteristicFields;
                partDto.Characteristics.Add(characteristicDto);
            }

            partDto.SharedCharacteristicsFields = ExtractSharedFields(allCharacteristicFields);
            logger.LogDebug("Shared characteristic fields for part {PartNumber}: {Keys}", partDto.PartNumber, string.Join(", ", partDto.SharedCharacteristicsFields.Keys));

            partDto.SharedMeasurementFields = ExtractSharedFields(allMeasurementFieldsPerPart);
            logger.LogDebug("Shared measurement fields for part {PartNumber}: {Keys}", partDto.PartNumber, string.Join(", ", partDto.SharedMeasurementFields.Keys));

            foreach (var c in partDto.Characteristics)
            {
                foreach (var key in partDto.SharedCharacteristicsFields.Keys)
                    c.CharacteristicFields.Remove(key);
                foreach (var key in partDto.SharedMeasurementFields.Keys)
                    c.SharedMeasurementFields.Remove(key);
            }

            dto.Parts.Add(partDto);
        }

        return dto;
    }

    private static IDictionary<string, string> ExtractSharedFields(IEnumerable<IDictionary<string, string>> fieldSets)
    {
        var all = fieldSets.ToList();
        if (all.Count == 0) return new Dictionary<string, string>();

        return all.First()
            .Where(kv => all.All(dict => dict.TryGetValue(kv.Key, out var val) && val == kv.Value))
            .ToDictionary(kv => kv.Key, kv => kv.Value);
    }

    private IDictionary<string, string> ExtractQDasFields(object obj, params string[] excludeProperties)
{
    var extracted = new Dictionary<string, string>();

    foreach (var prop in obj.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
    {
        if (excludeProperties.Contains(prop.Name)) continue;
        var attr = prop.GetCustomAttribute<QDasFieldAttribute>();
        if (attr == null) continue;

        var value = prop.GetValue(obj);
        var str = value?.ToString();

        if (string.IsNullOrWhiteSpace(str) ||
            value is 0 ||
            value is float f && f == 0 ||
            value is double d && d == 0 ||
            value is decimal m && m == 0 ||
            value is bool b && b == false ||
            value is DateTime dt && dt == DateTime.MinValue ||
            value is Guid g && g == Guid.Empty)
        {
            logger.LogDebug("Skipped default/empty field {Field} on {TypeName}", attr.Name, obj.GetType().Name);
            continue;
        }

        extracted[attr.Name] = str!;
    }

    logger.LogDebug("Extracted fields from {TypeName}: {Keys}", obj.GetType().Name, string.Join(", ", extracted.Keys));
    return extracted;
}
}