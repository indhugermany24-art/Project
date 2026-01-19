using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Models;

namespace ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Validation;

public class DefaultQDasPreprocessorValidator : IQDasPreprocessorValidator
{
    public Task<string[]> ValidateRequestDto(QDasRequestDto dto)
    {
        var duplicatePartNumbers = dto.Parts
            .GroupBy(p => p.PartNumber)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key);

        var errors = duplicatePartNumbers.Select(dup => $"Duplicate part number found: {dup}").ToList();

        foreach (var dasPartDto in dto.Parts)
        {
            if (string.IsNullOrWhiteSpace(dasPartDto.PartNumber))
            {
                errors.Add("Part number is required.");
            }

            var duplicateCharacteristicTitles = dasPartDto.Characteristics
                .GroupBy(c => c.CharacteristicTitle)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key);

            errors.AddRange(
                duplicateCharacteristicTitles.Select(dup =>
                    $"Duplicate characteristic title '{dup}' found in part '{dasPartDto.PartNumber}'"));

            foreach (var qDasCharacteristicDto in dasPartDto.Characteristics)
            {
                if (string.IsNullOrWhiteSpace(qDasCharacteristicDto.CharacteristicTitle))
                {
                    errors.Add("Characteristic title is required.");
                }

                if (qDasCharacteristicDto.Measurement.Count == 0)
                {
                    errors.Add(
                        $"Characteristic '{qDasCharacteristicDto.CharacteristicTitle}' in part '{dasPartDto.PartNumber}' has no measurements.");
                }

                errors.AddRange(
                    from measurement in qDasCharacteristicDto.Measurement
                    where string.IsNullOrWhiteSpace(measurement.Value)
                    select "Measurement value is required.");
            }
        }

        return Task.FromResult(errors.ToArray());
    }
}