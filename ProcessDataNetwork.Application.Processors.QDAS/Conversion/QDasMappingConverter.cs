using System.Reflection;
using Microsoft.Extensions.Logging;
using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Enums;
using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Models;
using ProcessDataNetwork.Application.Processors.QDAS.Conversion.Models;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model;
using ProcessDataNetwork.Application.Processors.QDAS.Models;
using ProcessDataNetwork.Application.Processors.QDAS.Models.Attributes;
using ProcessDataNetwork.Core.Package;

namespace ProcessDataNetwork.Application.Processors.QDAS.Conversion;

public class QDasMappingConverter(ILogger<QDasMappingConverter> logger) : IQDasConverter
{
    public Task<QDasConversionResult> Convert(
        Package package,
        QDasMappingProfile profile,
        QDasMappingMetadata metadata)
    {
        var result = new QDasConversionResult();

        var groupedSamples = GroupSamplesByPart(package, profile);

        foreach (var group in groupedSamples)
        {
            var part = CreateQDasPart(group.Key, package, group.Value.First(), profile);

            foreach (var sample in group.Value)
            {
                foreach (var parameter in sample.ParameterData)
                {
                    var characteristic = CreateCharacteristic(parameter);
                    AddMeasurements(characteristic, package, parameter, sample, profile);
                    part.Characteristics.Add(characteristic);
                }
            }

            result.Parts.Add(part);
        }

        return Task.FromResult(result);
    }

    private Dictionary<string, List<Sample>> GroupSamplesByPart(Package package, QDasMappingProfile profile)
    {
        logger.LogInformation("Grouping samples into parts using keys: {Keys}", string.Join(", ", profile.PartGroupingKeys));

        return package.Samples
            .GroupBy(sample => string.Join("|", profile.PartGroupingKeys.Select(key => ResolveValue(key, package, sample.Header))))
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    private QDasPart CreateQDasPart(string partKey, Package package, Sample sample, QDasMappingProfile profile)
    {
        var part = new QDasPart();
        foreach (var mapping in profile.Mappings.Where(m => m.TargetScope == QDasTargetScope.Part))
        {
            var value = !string.IsNullOrWhiteSpace(mapping.FixedValue)
                ? mapping.FixedValue
                : ResolveValue(mapping.SourcePath, package, sample.Header); // mapping.SourcePath might be null -> handled in ResolveValue
            SetQDasField(part, mapping.TargetKField, value);
        }

        logger.LogDebug("Created QDasPart with key {Key}", partKey);
        return part;
    }

    private QDasCharacteristic CreateCharacteristic(SampleData parameter)
    {
        return new QDasCharacteristic
        {
            Number = parameter.ParameterName,
            Description = parameter.ParameterName,
        };
    }

    private void AddMeasurements(QDasCharacteristic characteristic, Package package, SampleData parameter, Sample sample, QDasMappingProfile profile)
    {
        for (int i = 0; i < parameter.NumericValues.Length; i++)
        {
            var measurement = new QDasMeasurement
            {
                Value = parameter.NumericValues[i],
                DateTime = parameter.Timestamps.ElementAtOrDefault(i)
            };

            foreach (var mapping in profile.Mappings.Where(m => m.TargetScope == QDasTargetScope.Measurement))
            {
                var value = !string.IsNullOrWhiteSpace(mapping.FixedValue)
                    ? mapping.FixedValue
                    : ResolveValue(mapping.SourcePath, package, sample.Header); // handled
                SetQDasField(measurement, mapping.TargetKField, value);
            }

            characteristic.Measurements.Add(measurement);
        }
    }

    private string ResolveValue(string? path, Package package, SampleHeader header)
    {
        if (string.IsNullOrWhiteSpace(path))
            return string.Empty;

        if (path.StartsWith("PackageHeader."))
        {
            var prop = typeof(PackageHeader).GetProperty(path[14..]);
            return prop?.GetValue(package.Header)?.ToString() ?? string.Empty;
        }

        if (path.StartsWith("SampleHeader."))
        {
            var basePath = path[13..];
            if (basePath.EndsWith(']'))
            {
                var indexStart = basePath.IndexOf('[');
                var name = basePath[..indexStart];
                var index = int.Parse(basePath[(indexStart + 1)..^1]);
                var prop = typeof(SampleHeader).GetProperty(name);
                if (prop?.GetValue(header) is string[] arr && arr.Length > index)
                    return arr[index];
            }
            else
            {
                var prop = typeof(SampleHeader).GetProperty(basePath);
                return prop?.GetValue(header)?.ToString() ?? string.Empty;
            }
        }

        return string.Empty;
    }

    private void SetQDasField(object target, string kField, string? value)
    {
        var prop = target.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(p => p.GetCustomAttribute<QDasFieldAttribute>()?.Name == kField);

        if (prop != null && prop.CanWrite)
        {
            try
            {
                if (prop.PropertyType != typeof(string) && Nullable.GetUnderlyingType(prop.PropertyType) != null && value == string.Empty)
                {
                    value = null;
                }

                prop.SetValue(target, System.Convert.ChangeType(value, prop.PropertyType));
            }
            catch (InvalidCastException InvalidCastException)
            {
                logger.LogInformation(InvalidCastException.Message);
                logger.LogInformation($"Invalid cast exception occurred while trying to cast value {value} to object {prop.PropertyType}");
            }
            catch (Exception exception)
            {
                logger.LogInformation(exception.Message);
                logger.LogInformation($"An unknown exception occurred while trying to cast from value {value} to object {prop.PropertyType}");
            }
        }
    }
}
