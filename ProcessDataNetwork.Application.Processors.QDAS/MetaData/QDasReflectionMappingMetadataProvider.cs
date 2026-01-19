using System.Reflection;
using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Enums;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model.Enums;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model.Profiles;
using ProcessDataNetwork.Application.Processors.QDAS.Models;
using ProcessDataNetwork.Application.Processors.QDAS.Models.Attributes;
using ProcessDataNetwork.Application.Processors.QDAS.Models.Fields;
using ProcessDataNetwork.Core.Package;

namespace ProcessDataNetwork.Application.Processors.QDAS.MetaData;

public class QDasReflectionMappingMetadataProvider : IQDasMappingMetadataProvider
{
    public Task<QDasMappingMetadata> GetMetadata()
    {
        var metadata = new QDasMappingMetadata
        {
            AllTargetFields = GetAllTargetFields(),
            DefaultProfileTargetFields = GetDefaultTargetFields(),
            AllSourceFields = GetSourceFieldsFromModel(),
            InternalMappedTargetFields = GetInternallyMappedTargetFields(),
            RequiredTargetFields =GetRequiredTargetFields(),
            CatalogTargetFields = GetCatalogTargetFields(),
            ProfileTemplates = GetNamedMappingProfiles(),
        };

        return Task.FromResult(metadata);
    }

    private List<QDasTargetFieldInfo> GetCatalogTargetFields()
    {
        return GetAllTargetFields()
            .Where(f => f.IsCatalogField)
            .ToList();
    }

    private List<QDasTargetFieldInfo> GetRequiredTargetFields()
    {
        return GetAllTargetFields()
            .Where(f => f.IsRequired)
            .ToList();
    }

    private List<QDasTargetFieldInfo> GetInternallyMappedTargetFields()
    {
        return GetAllTargetFields()
            .Where(f => f.IsInternallyMapped)
            .ToList();
    }

    private List<QDasMappingProfileTemplate> GetNamedMappingProfiles()
    {
        return
        [
            new QDasMappingProfileTemplate
            {
                Name = "MVP Mapping",
                Description = "Required mapping for PDN MVP scenario",
                Mappings =
                [
                    new QDasMappingEntry { TargetKField = PartFields.LineNumber, SourcePath = "PackageHeader.Equipment" },
                    new QDasMappingEntry { TargetKField = PartFields.AreaPlantSector, SourcePath = "PackageHeader.Site" },
                    new QDasMappingEntry { TargetKField = PartFields.WorkCycleOperation, SourcePath = "PackageHeader.Process" },
                    new QDasMappingEntry { TargetKField = MeasurementFields.BatchNumber, SourcePath = "SampleHeader.BatchReferences[0]" },
                    new QDasMappingEntry { TargetKField = MeasurementFields.OperatorNumber, SourcePath = "SampleHeader.OperatorReferences[0]" },
                    new QDasMappingEntry { TargetKField = MeasurementFields.MachineNumber, SourcePath = "PackageHeader.Equipment" },
                ]
            },


            new QDasMappingProfileTemplate
            {
                Name = "Minimal Traceability",
                Description = "Includes just site, equipment, and batch tracking",
                Mappings =
                [
                    new QDasMappingEntry { TargetKField = PartFields.AreaPlantSector, SourcePath = "PackageHeader.Site" },
                    new QDasMappingEntry { TargetKField = PartFields.LineNumber, SourcePath = "PackageHeader.Equipment" },
                    new QDasMappingEntry { TargetKField = MeasurementFields.BatchNumber, SourcePath = "SampleHeader.BatchReferences[0]" },
                ]
            },
        ];
    }

    private List<QDasTargetFieldInfo> GetDefaultTargetFields()
    {
        var all = GetAllTargetFields();

        var defaultKFields = new[]
        {
            PartFields.WorkCycleOperation,
            PartFields.LineNumber,
            PartFields.AreaPlantSector,
            PartFields.TestBegin,
            MeasurementFields.PartIdent,
            MeasurementFields.BatchNumber,
            MeasurementFields.WorkPieceFixtureNumber,
            MeasurementFields.SpindleNumber,
            MeasurementFields.OperatorNumber,
            MeasurementFields.OrderNumber,
            MeasurementFields.MachineNumber,
        };

        return all
            .Where(f => defaultKFields.Contains(f.KField))
            .ToList();
    }

    private List<QDasTargetFieldInfo> GetAllTargetFields()
    {
        var fields = new List<QDasTargetFieldInfo>();

        fields.AddRange(GetFieldsFromModel(typeof(QDasPart), QDasTargetScope.Part));
        fields.AddRange(GetFieldsFromModel(typeof(QDasCharacteristic), QDasTargetScope.Characteristic));
        fields.AddRange(GetFieldsFromModel(typeof(QDasMeasurement), QDasTargetScope.Measurement));

        return fields;
    }

    private static IEnumerable<QDasTargetFieldInfo> GetFieldsFromModel(Type modelType, QDasTargetScope scope)
    {
        return modelType
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Select(p => new { Prop = p, Attr = p.GetCustomAttribute<QDasFieldAttribute>() })
            .Where(x => x.Attr != null)
            .Select(x =>
            {
                var valueType = GetValueTypeFromPropertyType(x.Prop.PropertyType);

                return new QDasTargetFieldInfo(
                    kField: x.Attr!.Name,
                    qDasDescription: string.IsNullOrWhiteSpace(x.Attr.Description) ? x.Prop.Name : x.Attr.Description,
                    targetScope: scope,
                    valueType: valueType,
                    isRequired: x.Attr.IsRequired,
                    isCatalogField: x.Attr.IsCatalogField,
                    isInternallyMapped: x.Attr.IsInternallyMapped,
                    internalDescription: x.Attr.InternalMDescription
                );
            });
    }

    private static KFieldValueType GetValueTypeFromPropertyType(Type type)
    {
        if (type == typeof(string))
            return KFieldValueType.Ascii;

        if (type == typeof(float) || type == typeof(double) || type == typeof(decimal) ||
            type == typeof(int) || type == typeof(long) ||
            type == typeof(short) || type == typeof(byte) ||
            type == typeof(uint) || type == typeof(ulong) ||
            type == typeof(ushort) || type == typeof(sbyte))
            return KFieldValueType.Number;

        // fallback if unknown type
        return KFieldValueType.Ascii;
    }

    private List<QDasSourceFieldInfo> GetSourceFieldsFromModel()
    {
        var sourceFields = new List<QDasSourceFieldInfo>();

        // PackageHeader properties
        foreach (var prop in typeof(PackageHeader).GetProperties())
        {
            var path = $"PackageHeader.{prop.Name}";
            sourceFields.Add(new QDasSourceFieldInfo(path, $"{prop.Name} (Package)", QDasSourceScope.PackageHeader));
        }

        // SampleHeader properties
        foreach (var prop in typeof(SampleHeader).GetProperties())
        {
            if (prop.PropertyType != typeof(string[]))
            {
                continue;
            }

            for (var i = 0; i < 5; i++) // show 3 sample index paths per field
            {
                var path = $"SampleHeader.{prop.Name}[{i}]";
                sourceFields.Add(new QDasSourceFieldInfo(path, $"{prop.Name}[{i}] (Sample)", QDasSourceScope.SampleHeader));
            }
        }

        return sourceFields;
    }
}