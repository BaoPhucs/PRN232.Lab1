using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace PRN232.Lab3.Common.Telemetry
{
    public static class TelemetryExtensions
    {
        /// <summary>
        /// Wires up ASP.NET Core + outgoing HttpClient tracing, exported via OTLP to the Jaeger
        /// all-in-one container, so a request's path across services (Gateway -> Course Service
        /// -> gRPC -> Student Service) shows up as one connected trace in the Jaeger UI.
        /// </summary>
        public static IServiceCollection AddLab3OpenTelemetry(
            this IServiceCollection services,
            string serviceName,
            IConfiguration config,
            Action<TracerProviderBuilder>? configureTracing = null)
        {
            var otlpEndpoint = config["OpenTelemetry:OtlpEndpoint"] ?? "http://jaeger:4317";

            services.AddOpenTelemetry()
                .ConfigureResource(r => r.AddService(serviceName))
                .WithTracing(tracing =>
                {
                    tracing
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddOtlpExporter(o => o.Endpoint = new Uri(otlpEndpoint));
                    configureTracing?.Invoke(tracing);
                });

            return services;
        }
    }
}
