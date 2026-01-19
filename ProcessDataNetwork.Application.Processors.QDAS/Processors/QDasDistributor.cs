using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Validation;
using ProcessDataNetwork.Application.Processors.QDAS.Conversion;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData;
using ProcessDataNetwork.Application.Processors.QDAS.Options;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer;
using ProcessDataNetwork.Core.Attributes;
using ProcessDataNetwork.Core.Audit;
using ProcessDataNetwork.Core.Audit.Models.Enums;
using ProcessDataNetwork.Core.BlobStorage.Enums;
using ProcessDataNetwork.Core.Package;
using ProcessDataNetwork.Core.Pipeline.Runtime;
using ProcessDataNetwork.Core.Processors;
using ProcessDataNetwork.Core.Processors.Base;
using ProcessDataNetwork.Core.Processors.Enums;

namespace ProcessDataNetwork.Application.Processors.QDAS.Processors;

[ProcessorClass(ProcessorClass.Distributor)]
[ProcessorName(nameof(QDasDistributor))]
[ProcessorDescription("Distributes data to QDAS SPC system")]
[ProcessorConfigurationPanel(typeof(QDasDistributorConfigPanel))]
public class QDasDistributor(
    PipelineRuntimeInformation runtimeInformation,
    IQDasMappingValidator validator,
    IQDasMappingMetadataProvider metadataProvider,
    IQDasConverter converter,
    IQDasInterface qDasInterface,
    IAuditStore auditor,
    IOptions<QDasProcessorOptions> options,
    ILogger<QDasDistributor> logger)
    : BaseProcessor<QDasDistributorOptions>(runtimeInformation, auditor, logger)
{
    private readonly IAuditStore _auditor = auditor;

    protected override async Task<ProcessorResult> RunProcessor(Package package)
    {
        var metadata = await metadataProvider.GetMetadata();

        var validationErrors = await validator.Validate(Options.MappingProfile, metadata);

        if (validationErrors.Count != 0)
        {
            foreach (var validationError in validationErrors)
            {
                AddEvent("Validation error: " + validationError, ProcessingEventSeverity.Error);
            }

            return BuildResult(ProcessorResultState.Failed);
        }

        var qDasConversionResult = await converter.Convert(package, Options.MappingProfile, metadata);

        await _auditor.AuditProcessorData(ProcessorDataSlot.Slot0, RuntimeInformation, "QDAS Data", qDasConversionResult, BlobContentType.Json);

        QDasTransferResult transferResult;

        if (options.Value.UsePushTransfer)
        {
            transferResult = await qDasInterface.Push(qDasConversionResult, package.Header.Equipment, package.Header.Process, Options.QdasDistributorRunMode);
        }
        else
        {
            // This line is never executed because UsePushTranfer is always true right now
            transferResult = await qDasInterface.GetDfqFile(qDasConversionResult);
        }

        if (transferResult.Errors.Count != 0)
        {
            foreach (var transferError in transferResult.Errors)
            {
                AddEvent("Transfer error:" + transferError, ProcessingEventSeverity.Error);
            }

            return BuildResult(ProcessorResultState.Failed);
        }

        return BuildResult(ProcessorResultState.Succeeded);
    }
}