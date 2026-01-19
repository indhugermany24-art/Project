using Microsoft.Extensions.Logging;
using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Models;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model;

namespace ProcessDataNetwork.Application.Processors.QDAS.Configuration.Validation;

public class DefaultQDasMappingValidator(ILogger<DefaultQDasMappingValidator> logger) : IQDasMappingValidator
{
    public Task<List<string>> Validate(QDasMappingProfile profile, QDasMappingMetadata metadata)
    {
        var errors = new List<string>();

        errors.AddRange(ValidateRequiredFields(profile, metadata));
        errors.AddRange(ValidateTargetFields(profile, metadata));
        errors.AddRange(ValidateSourcePaths(profile, metadata));
        errors.AddRange(ValidateDuplicateMappings(profile, metadata));
        errors.AddRange(ValidateScopeCompatibility(profile, metadata));
        errors.AddRange(ValidatePartGroupingKeys(profile, metadata));

        if (errors.Count == 0)
        {
            logger.LogInformation("Validation succeeded.");
        }
        else
        {
            foreach (var error in errors)
            {
                logger.LogWarning("Validation failed with error: {Error}", error);
            }
        }

        return Task.FromResult(errors);
    }

    private IEnumerable<string> ValidatePartGroupingKeys(QDasMappingProfile profile, QDasMappingMetadata metadata)
    {
        var knownPaths = metadata.AllSourceFields.Select(f => f.Path).ToHashSet();

        if (profile.PartGroupingKeys.Count == 0)
        {
            yield return "Error: Part grouping key is missing.";
            yield break;
        }

        foreach (var key in profile.PartGroupingKeys)
        {
            if (!knownPaths.Contains(key))
            {
                yield return $"Error:Part grouping key {key} is invalid.";
            }
        }
    }

    private IEnumerable<string> ValidateRequiredFields(QDasMappingProfile profile, QDasMappingMetadata metadata)
    {
        foreach (var targetFieldInfo in metadata.RequiredTargetFields.Where(f => !f.IsInternallyMapped))
        {
            if (profile.Mappings.All(m => m.TargetKField != targetFieldInfo.KField))
                yield return $"Error: Required target field {targetFieldInfo} is missing.";
        }
    }

    private IEnumerable<string> ValidateTargetFields(QDasMappingProfile profile, QDasMappingMetadata metadata)
    {
        var knownKFields = metadata.AllTargetFields.Select(t => t.KField).ToHashSet();

        foreach (var m in profile.Mappings)
        {
            if (!knownKFields.Contains(m.TargetKField))
                yield return $"Error: Unknown target field {m.TargetKField}";
        }
    }

    private IEnumerable<string> ValidateSourcePaths(QDasMappingProfile profile, QDasMappingMetadata metadata)
    {
        var knownSources = metadata.AllSourceFields.Select(s => s.Path).ToHashSet();
        var internalKFields = metadata.InternalMappedTargetFields.Select(f => f.KField).ToHashSet();

        foreach (var m in profile.Mappings)
        {
            if (internalKFields.Contains(m.TargetKField))
                continue; // skip internal mappings

            if (string.IsNullOrWhiteSpace(m.SourcePath) && string.IsNullOrWhiteSpace(m.FixedValue))
            {
                yield return $"Error: Target field '{m.TargetKField}' has no source assigned.";
            }

            if (!string.IsNullOrWhiteSpace(m.SourcePath) && !knownSources.Contains(m.SourcePath))
            {
                yield return $"Error: Invalid source field {m.SourcePath}.";
            }
        }
    }

    private IEnumerable<string> ValidateDuplicateMappings(QDasMappingProfile profile, QDasMappingMetadata metadata)
    {
        var internalKFields = metadata.InternalMappedTargetFields.Select(f => f.KField).ToHashSet();

        var duplicateKTargets = profile.Mappings
            .Where(m => !internalKFields.Contains(m.TargetKField))
            .GroupBy(m => m.TargetKField)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key);

        foreach (var dup in duplicateKTargets)
            yield return $"Error: Multiple mappings for target field: {dup}.";
    }

    private IEnumerable<string> ValidateScopeCompatibility(QDasMappingProfile profile, QDasMappingMetadata metadata)
    {
        var targetMap = metadata.AllTargetFields.ToDictionary(t => t.KField);

        var internalKFields = metadata.InternalMappedTargetFields.Select(f => f.KField).ToHashSet();

        foreach (var m in profile.Mappings)
        {
            if (internalKFields.Contains(m.TargetKField))
                continue;

            if (targetMap.TryGetValue(m.TargetKField, out var meta))
            {
                if (meta.TargetScope != m.TargetScope)
                {
                    yield return $"Error: Scope mismatch for {m.TargetKField}: expected {meta.TargetScope}, got {m.TargetScope}";
                }
            }
        }
    }
}