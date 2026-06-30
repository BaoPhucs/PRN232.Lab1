using Microsoft.Extensions.Caching.Distributed;
using Polly;
using PRN232.Lab3.Protos;
using System.Text.Json;

namespace PRN232.Lab3.CourseService.Services.Grpc
{
    public class StudentGrpcClient : IStudentGrpcClient
    {
        private static readonly DistributedCacheEntryOptions CacheOptions = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60)
        };

        private readonly StudentGrpcService.StudentGrpcServiceClient _client;
        private readonly IDistributedCache _cache;
        private readonly IAsyncPolicy _resiliencePolicy;

        public StudentGrpcClient(StudentGrpcService.StudentGrpcServiceClient client, IDistributedCache cache, IAsyncPolicy resiliencePolicy)
        {
            _client = client;
            _cache = cache;
            _resiliencePolicy = resiliencePolicy;
        }

        // Not cached: enrollment creation must see the current state of Student Service, not a
        // stale cached existence check.
        public async Task<bool> StudentExistsAsync(int studentId)
        {
            var reply = await _resiliencePolicy.ExecuteAsync(
                () => _client.StudentExistsAsync(new StudentByIdRequest { StudentId = studentId }).ResponseAsync);
            return reply.Exists;
        }

        /// <summary>
        /// Cached in Redis for 60s — student profile fields (name/email/phone) change rarely, so
        /// repeated ?expand=student / course roster lookups don't re-hit Student Service via gRPC
        /// on every request.
        /// </summary>
        public async Task<StudentGrpcInfo?> GetStudentAsync(int studentId)
        {
            var cacheKey = $"student:{studentId}";
            var cached = await _cache.GetStringAsync(cacheKey);
            if (cached != null)
                return JsonSerializer.Deserialize<StudentGrpcInfo>(cached);

            var reply = await _resiliencePolicy.ExecuteAsync(
                () => _client.GetStudentByIdAsync(new StudentByIdRequest { StudentId = studentId }).ResponseAsync);
            if (!reply.Found) return null;

            var info = new StudentGrpcInfo
            {
                StudentId = reply.StudentId,
                StudentCode = reply.StudentCode,
                FullName = reply.FullName,
                Email = reply.Email,
                PhoneNumber = string.IsNullOrEmpty(reply.PhoneNumber) ? null : reply.PhoneNumber
            };

            await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(info), CacheOptions);
            return info;
        }
    }
}
