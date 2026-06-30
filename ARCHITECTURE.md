# PRN232 Lab 3 — Architecture Report
## gRPC & Microservices Architecture for the LMS

---

## 1. Service Decomposition

The Lab 1/2 monolith (`PRN232.Lab2.API` / `.Services` / `.Repositories`) was split into **three independent ASP.NET Core Web API microservices**, each following the same 3-layer Clean Architecture (API → Services → Repositories) used in the original monolith, plus an **API Gateway**:

| Service | Responsibility | Projects |
|---|---|---|
| **Identity Service** | Authentication, JWT issuance/validation, refresh tokens | `PRN232.Lab3.IdentityService.{API,Services,Repositories}` |
| **Student Service** | Student CRUD, also exposes a **gRPC server** | `PRN232.Lab3.StudentService.{API,Services,Repositories}` |
| **Course Service** | Courses, Subjects, Semesters, Enrollments; consumes Student Service via **gRPC client** | `PRN232.Lab3.CourseService.{API,Services,Repositories}` |
| **API Gateway** | Single entry point, JWT validation, request routing | `PRN232.Lab3.Gateway` (YARP) |

A small shared library, **`PRN232.Lab3.Common`**, holds only cross-cutting, domain-free code reused by all three services: the `ApiResponse<T>`/`PagedResponse<T>` envelope, `BaseApiController` (field-selection, paging, XML/JSON negotiation helpers), and `ExceptionMiddleware`. It contains **no entities and no business logic**, so each service remains independently deployable — this is a shared kernel, not a coupling point.

Each service keeps the Lab 1/2 features that were already working: JWT auth, BCrypt password hashing, FluentValidation, `[RegularExpression]`/`[FptuStudentCode]` custom validation, API versioning (v1 + v2), XML/JSON content negotiation, `?fields=`/`?expand=`/`?search=`/`?sort=` query support, and role-based `[Authorize(Roles="Admin")]` on destructive operations.

## 2. Database Design

Each service owns an **isolated PostgreSQL database** — no service reads another service's database directly, satisfying the "no shared DB access" requirement:

| Database | Container | Tables |
|---|---|---|
| `IdentityDb` | `identity-db` | `Users`, `RefreshTokens` |
| `StudentDb` | `student-db` | `Students` (StudentId, StudentCode, FullName, Email, DateOfBirth, PhoneNumber) |
| `CourseDb` | `course-db` | `Courses`, `Subjects`, `Semesters`, `Enrollments` |

**Key design decision — breaking the `Enrollment → Student` foreign key:** in the monolith, `Enrollment` had an EF Core navigation property to `Student` and queries used `.Include(e => e.Student)`. Since `Student` now lives in a different database, this is no longer possible (and is exactly what the lab prohibits). `Enrollment.StudentId` is kept as a **plain `int`** with no navigation property; whenever student details are needed (e.g. `?expand=student` on an enrollment, or listing a course's enrolled students), Course Service fetches them via the **gRPC client** instead of a SQL join. Seed data keeps `StudentId` values 1–50 aligned across `StudentDb` and `CourseDb` since there is no cross-database FK to enforce referential integrity automatically.

Each service uses `DbContext.Database.EnsureCreated()` with EF Core `HasData()` seeding (same pattern as Lab 2), so `docker compose up` produces a fully-seeded environment with no manual migration step.

## 3. API Gateway Configuration

The gateway uses **YARP (Yarp.ReverseProxy)**, chosen over Ocelot for its native integration with ASP.NET Core's `AddAuthentication`/`AddJwtBearer` and per-route `RequireAuthorization()`, avoiding an extra translation layer.

Routing rules (`PRN232.Lab3.Gateway/appsettings.json`):

```
/api/auth/**            (no version) → Identity Service   [anonymous]
/api/v{version}/auth/**             → Identity Service   [anonymous]
/api/v{version}/students/**         → Student Service    [JWT required]
/api/v{version}/courses/**          → Course Service     [JWT required]
/api/v{version}/enrollments/**      → Course Service     [JWT required]
/api/v{version}/subjects/**         → Course Service     [JWT required]
/api/v{version}/semesters/**        → Course Service     [JWT required]
```

The gateway validates the JWT (same signing key/issuer/audience across all services, via shared environment variables) **before** proxying; routes marked `anonymous` (login/refresh) bypass this check. As **defense in depth**, each downstream service *also* independently validates JWTs — this both protects against direct (non-gateway) access and keeps each service's own Swagger "Authorize" button functional for isolated testing, which the lab's testing requirements call for per service.

## 4. gRPC Communication Flow

`Protos/student.proto` defines the contract shared by both sides:

```protobuf
service StudentGrpcService {
  rpc GetStudentById (StudentByIdRequest) returns (StudentReply);
  rpc StudentExists (StudentByIdRequest) returns (StudentExistsReply);
}
```

- **Server**: Student Service implements `StudentGrpcServiceImpl` and exposes it on a **dedicated HTTP/2 cleartext (h2c) Kestrel endpoint, port 8081** — separate from the REST API's HTTP/1.1 port 8080. (Mixing HTTP/1.1 and HTTP/2 cleartext on one Kestrel port without TLS proved unreliable — ALPN-based protocol negotiation requires TLS — so the two protocols are split onto dedicated ports.)
- **Client**: Course Service registers a strongly-typed client via `AddGrpcClient<StudentGrpcService.StudentGrpcServiceClient>()` pointed at `http://student-service:8081`, wrapped behind an `IStudentGrpcClient` interface (`StudentGrpcClient`) so the business layer never depends on the generated gRPC stub directly.

**Enroll Student into Course flow** (the required business scenario):

```
Client → API Gateway (JWT validated) → Course Service.EnrollmentsController
       → EnrollmentService.CreateEnrollmentAsync()
       → gRPC StudentExists(studentId) → Student Service (StudentDb)
       → if exists: insert Enrollment row in CourseDb → 201 Created
       → if not exists: NotFoundException → ExceptionMiddleware → 404
```

The same gRPC client also backs `?expand=student` on enrollment endpoints and the "students enrolled in a course" listing — both fetch student details per-ID via `GetStudentById` instead of a SQL join.

## 5. Logging

All four web projects (Gateway + 3 services) use **Serilog** (`Serilog.AspNetCore`) with `app.UseSerilogRequestLogging()`, which logs Request Path, HTTP Method, Status Code, and Execution Time for every request out of the box — replacing the Lab 2 hand-rolled `LoggingMiddleware`.

## 6. Deployment

`docker-compose.yml` defines all **7 required containers**: `api-gateway`, `identity-service`, `student-service`, `course-service`, `identity-db`, `student-db`, `course-db`, each with its own Dockerfile (multi-stage build, same pattern as Lab 2). Services communicate over the default Docker Compose network using container DNS names (`student-service`, `course-db`, etc.). The gateway is exposed on host port 8080; each service is also exposed on its own host port (8089/8090/8091) for direct Swagger-based testing independent of the gateway.

## 7. Bonus Features (+10%)

Three additional infrastructure containers (`redis`, `jaeger`, `rabbitmq`) bring the total to 10 containers — all public images, no external accounts required.

| Feature | Implementation |
|---|---|
| **Polly Circuit Breaker for gRPC Clients** | `StudentGrpcClient` (Course Service) wraps every gRPC call to Student Service in a Polly policy: 3 retries (200ms backoff) then a circuit breaker that opens after 5 consecutive failures for 30s. Applied at the call site rather than via `AddPolicyHandler`, because `Grpc.Net.Client`'s connection balancer fails below the `HttpClient` handler pipeline that `AddPolicyHandler` wraps. When open, `BrokenCircuitException` is mapped by `ExceptionMiddleware` to **503 Service Unavailable** instead of a generic 500 — verified by stopping `student-service`: first call fails slow (~8s, exhausting retries), then the circuit opens and subsequent calls fail fast (~9ms, 503) until the breaker auto-recovers. |
| **Redis Cache** | Course Service caches `GetStudentById` gRPC results in Redis (`IDistributedCache`, 60s TTL) — `?expand=student` and course-roster lookups hit the cache instead of re-calling Student Service on every request. `StudentExists` (the enrollment-validation check) is **not** cached, since it must reflect current state. Measured: first call ~400ms (gRPC miss) → second call ~35ms (cache hit). |
| **OpenTelemetry Distributed Tracing** | All 4 web projects (Gateway, Identity, Student, Course) export ASP.NET Core + HttpClient (+ gRPC client, on Course Service) spans via OTLP to a Jaeger all-in-one container. Because YARP and the gRPC client both run over instrumented `HttpClient`s, a single request's trace spans Gateway → Course Service → gRPC → Student Service as one connected trace, viewable at `http://localhost:16686`. |
| **RabbitMQ Integration** | Course Service publishes an `enrollment.created` event (topic exchange `lms.events`) after every successful enrollment; Student Service runs a `BackgroundService` consumer bound to that routing key and logs receipt — demonstrating asynchronous, decoupled cross-service messaging alongside the synchronous gRPC validation call. Both publisher and consumer degrade gracefully (log a warning, don't crash the service) if RabbitMQ is unreachable. Management UI at `http://localhost:15672` (guest/guest). |

## 8. Testing Summary

| Scenario | Result |
|---|---|
| Login (`/api/auth/login`, admin/123456) | 200, JWT issued |
| Protected API access with valid JWT | 200 |
| Unauthorized request (no JWT) | 401 |
| gRPC `StudentExists` call from Course → Student | Data returned successfully |
| Enroll valid student | 201 Created |
| Enroll non-existent student (gRPC rejects) | 404, no DB write |
| Role-based: non-admin DELETE | 403 |
| XML content negotiation (`Accept: application/xml`) | 200, XML body |
| API versioning (v1 / v2 / version-less auth) | All routes resolve correctly |
