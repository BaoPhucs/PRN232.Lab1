using Grpc.Core;
using Polly;
using System.Net.Sockets;

namespace PRN232.Lab3.CourseService.API.Resilience
{
    /// <summary>
    /// Resilience policy wrapped directly around individual gRPC calls to Student Service.
    /// gRPC's Grpc.Net.Client connection balancer establishes sockets below the HttpClient
    /// message-handler pipeline, so HTTP-level Polly policies (AddPolicyHandler) never see these
    /// failures — wrapping the call site itself is the reliable way to apply retry/circuit
    /// breaking to a gRPC client.
    /// </summary>
    public static class GrpcResiliencePolicies
    {
        /// <summary>
        /// Retries transient gRPC/transport failures 3 times, then (after 5 consecutive failures)
        /// opens the circuit for 30s so calls fail fast instead of piling up against a Student
        /// Service that is down.
        /// </summary>
        public static IAsyncPolicy BuildStudentServicePolicy()
        {
            var retry = Policy
                .Handle<RpcException>()
                .Or<SocketException>()
                .Or<HttpRequestException>()
                .WaitAndRetryAsync(3, attempt => TimeSpan.FromMilliseconds(200 * attempt));

            var circuitBreaker = Policy
                .Handle<RpcException>()
                .Or<SocketException>()
                .Or<HttpRequestException>()
                .CircuitBreakerAsync(
                    exceptionsAllowedBeforeBreaking: 5,
                    durationOfBreak: TimeSpan.FromSeconds(30));

            return Policy.WrapAsync(retry, circuitBreaker);
        }
    }
}
