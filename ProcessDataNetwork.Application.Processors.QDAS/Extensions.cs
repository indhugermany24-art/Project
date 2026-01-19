using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Validation;
using ProcessDataNetwork.Application.Processors.QDAS.Conversion;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData;
using ProcessDataNetwork.Application.Processors.QDAS.Options;
using ProcessDataNetwork.Application.Processors.QDAS.Processors;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Mapping;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Options;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Validation;
using ProcessDataNetwork.Core.Processors;
using ProcessDataNetwork.Core.Processors.Factory;

namespace ProcessDataNetwork.Application.Processors.QDAS;

public static class Extensions
{
    public static IServiceCollection AddQDasDistribution(
        this IServiceCollection services)
    {
        services.AddProcessorsFromAssemblyContaining<QDasDistributor>();

        services.AddOptions<QDasProcessorOptions>().BindConfiguration("QDasProcessor");
        services.AddOptions<QDasPreprocessorInterfaceOptions>().BindConfiguration("QDasPreprocessorApi");

        services.AddScoped<IQDasMappingValidator, DefaultQDasMappingValidator>();
        services.AddScoped<IQDasConverter, QDasMappingConverter>();
        services.AddScoped<IQDasMappingMetadataProvider, QDasReflectionMappingMetadataProvider>();
        services.AddScoped<IQDasPreprocessorDtoMapper, DefaultPreprocessorIqDasPreprocessorDtoMapper>();
        services.AddScoped<IQDasPreprocessorValidator, DefaultQDasPreprocessorValidator>();

        services.AddHttpClient<IQDasInterface, QDasPreprocessorInterface>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<QDasPreprocessorInterfaceOptions>>().Value;

            if (string.IsNullOrWhiteSpace(options.ApiBaseUrl))
                throw new InvalidOperationException("QDasPreprocessorApi:ApiBaseUrl is not configured.");

            client.BaseAddress = new Uri(options.ApiBaseUrl);
        });

        services.Scan(scan => scan
            .FromAssemblyOf<QDasDistributor>()
            .AddClasses(classes => classes.AssignableTo<IProcessor>())
            .AsSelfWithInterfaces()
            .WithScopedLifetime());

        return services;
    }
}