using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;
using ProcessDataNetwork.Application.Processors.QDAS.Conversion.Models;
using ProcessDataNetwork.Application.Processors.QDAS.Enums;
using ProcessDataNetwork.Application.Processors.QDAS.Services;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Mapping;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Models;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Options;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Validation;
using ProcessDataNetwork.Core.Audit;
using ProcessDataNetwork.Core.Audit.Models.Enums;
using ProcessDataNetwork.Core.BlobStorage.Enums;
using ProcessDataNetwork.Core.Pipeline.Runtime;

namespace ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor;

public class QDasPreprocessorInterface(
    IQDasPreprocessorDtoMapper mapper,
    IQDasPreprocessorValidator validator,
    IAuditStore auditor,
    PipelineRuntimeInformation runtimeInfo,
    HttpClient client,
    IQDasFileHandling fileHandling
    ) : IQDasInterface
{

    private static JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public async Task<QDasTransferResult> Push(
    QDasConversionResult conversionResult,
    string equipment,
    string process,
    QdasDistributorRunMode runMode = QdasDistributorRunMode.QDAS)
    {
        var transferResult = new QDasTransferResult { Success = false };

        var qDasRequestDto = mapper.Map(conversionResult);

        await auditor.AuditProcessorData(
            ProcessorDataSlot.Slot1, runtimeInfo, "QDAS API data", qDasRequestDto, BlobContentType.Json);

        var validationErrors = await validator.ValidateRequestDto(qDasRequestDto);
        if (validationErrors.Length != 0)
        {
            transferResult.Errors.AddRange(validationErrors);
            return transferResult;
        }

        switch (runMode)
        {
            case QdasDistributorRunMode.QDAS:
                {
                    var apiPostResponse = await SendQDasApiRequestAsync("/api/QDasConverter/WriteDfqFileToServer", qDasRequestDto);
                    if (!apiPostResponse.TransferResult.Success)
                    {
                        transferResult.Errors.AddRange(apiPostResponse.TransferResult.Errors);
                        return transferResult;
                    }

                    transferResult.Success = true;
                    return transferResult;
                }

            case QdasDistributorRunMode.CMM:
                {
                    var apiPostResponse = await SendQDasApiRequestAsync("/api/QDasConverter/GetDfqFile", qDasRequestDto);
                    if (!apiPostResponse.TransferResult.Success)
                    {
                        transferResult.Errors.AddRange(apiPostResponse.TransferResult.Errors);
                        return transferResult;
                    }

                    var deserializedResponse = apiPostResponse.ResponseDto!;
                    var base64String = deserializedResponse.PartDfqFilesBase64?.Values?.FirstOrDefault();

                    if (string.IsNullOrWhiteSpace(base64String))
                    {
                        transferResult.Errors.Add("No DFQ file received from QDasConverter/GetDfqFile.");
                        return transferResult;
                    }

                    var saveFileResult = await fileHandling.SendDfqToCmmExportPath(base64String, equipment, process);
                    if (!saveFileResult.Success)
                    {
                        transferResult.Errors.AddRange(saveFileResult.Errors);
                        return transferResult;
                    }

                    transferResult.Success = true;
                    return transferResult;
                }

            case QdasDistributorRunMode.Test:
                {
                    await fileHandling.WriteOutputDataToFile(qDasRequestDto);
                    transferResult.Success = true;
                    return transferResult;
                }

            default:
                transferResult.Errors.Add($"Unsupported run mode: {runMode}");
                return transferResult;
        }
    }

    private sealed record ApiPostResponse(
        QDasTransferResult TransferResult,
        QDasResponseDto? ResponseDto);

    private async Task<ApiPostResponse> SendQDasApiRequestAsync(string apiEndpoint, QDasRequestDto requestData)
    {
        var transferResult = new QDasTransferResult { Success = false };

        HttpResponseMessage httpResponseMessage;
        try
        {
            httpResponseMessage = await client.PostAsJsonAsync(apiEndpoint, requestData, _jsonSerializerOptions);
        }
        catch (Exception exception)
        {
            transferResult.Errors.Add($"HTTP error calling '{apiEndpoint}': {exception.Message}");
            return new ApiPostResponse(transferResult, null);
        }

        Console.WriteLine("API Result from {0}: {1}", apiEndpoint, httpResponseMessage);
        Console.WriteLine("Status Code: {0}", httpResponseMessage.StatusCode);

        if (!httpResponseMessage.IsSuccessStatusCode)
        {
            transferResult.Errors.Add($"HTTP {(int)httpResponseMessage.StatusCode} from '{apiEndpoint}'.");
            return new ApiPostResponse(transferResult, null);
        }

        QDasResponseDto? deserializedResponse;
        try
        {
            deserializedResponse = await httpResponseMessage.Content.ReadFromJsonAsync<QDasResponseDto>(_jsonSerializerOptions);
        }
        catch (Exception exception)
        {
            transferResult.Errors.Add($"Deserialization error from '{apiEndpoint}': {exception.Message}");
            return new ApiPostResponse(transferResult, null);
        }

        if (deserializedResponse is null)
        {
            transferResult.Errors.Add($"Empty or invalid JSON from '{apiEndpoint}'.");
            return new ApiPostResponse(transferResult, null);
        }

        if (deserializedResponse.IsFailure || !deserializedResponse.IsSuccess)
        {
            transferResult.Errors.Add($"{apiEndpoint} signaled failure.");
            AddApiErrors(transferResult, deserializedResponse.Errors);
            return new ApiPostResponse(transferResult, deserializedResponse);
        }

        transferResult.Success = true;
        return new ApiPostResponse(transferResult, deserializedResponse);
    }

    private static void AddApiErrors(QDasTransferResult targetTransferResult, IList<ErrorDto> errors)
    {
        if (errors == null) return;
        foreach (var errorDto in errors)
        {
            targetTransferResult.Errors.Add($"{errorDto.ErrorCode}: {errorDto.ErrorDescription}");
        }
    }

    public async Task<QDasTransferResult> GetDfqFile(QDasConversionResult result)
    {
        var qDasRequestDto = mapper.Map(result);

        var apiResult = await client.PostAsJsonAsync("/api/QDasConverter/GetDfqFile", qDasRequestDto);

        apiResult.EnsureSuccessStatusCode();

        return new QDasTransferResult();
    }
}