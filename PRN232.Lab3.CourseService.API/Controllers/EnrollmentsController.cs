using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN232.Lab3.Common.Controllers;
using PRN232.Lab3.Common.Models;
using PRN232.Lab3.CourseService.Services.Interfaces;
using PRN232.Lab3.CourseService.Services.Models.Request;
using PRN232.Lab3.CourseService.Services.Models.Response;

namespace PRN232.Lab3.CourseService.API.Controllers
{
    /// <summary>Manages enrollment resources.</summary>
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Authorize]
    public class EnrollmentsController : BaseApiController
    {
        private readonly IEnrollmentService _svc;
        public EnrollmentsController(IEnrollmentService svc) => _svc = svc;

        /// <summary>Get a paginated list of enrollments. Supports ?search, ?sort, ?page, ?size, ?fields, ?expand=student,course.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<EnrollmentResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEnrollments([FromQuery] QueryRequest request)
        {
            var result = await _svc.GetEnrollmentsAsync(request);
            return OkPagedWithFields(result.Items, request.Fields, request, result.TotalItems);
        }

        /// <summary>Get an enrollment by ID. Use ?expand=student,course, ?fields to select specific fields.</summary>
        [HttpGet("{id:int}", Name = "GetEnrollmentById")]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEnrollmentById([FromRoute] int id, [FromQuery] string? expand = null, [FromQuery] string? fields = null)
        {
            var result = await _svc.GetEnrollmentByIdAsync(id, expand ?? "");
            if (result == null) return NotFoundResponse("Enrollment");
            return OkResponseWithFields(result, fields);
        }

        /// <summary>
        /// Enroll a student into a course. Verifies the student exists via gRPC call to Student
        /// Service before creating the enrollment — enrollment is only allowed for valid students.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CreateEnrollment([FromBody] CreateEnrollmentRequest request)
        {
            var result = await _svc.CreateEnrollmentAsync(request);
            return CreatedResponse(nameof(GetEnrollmentById), new { id = result.EnrollmentId, version = "1.0" }, result, "Enrollment created successfully");
        }

        /// <summary>Update enrollment status or enroll date.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateEnrollment([FromRoute] int id, [FromBody] UpdateEnrollmentRequest request)
        {
            var result = await _svc.UpdateEnrollmentAsync(id, request);
            if (result == null) return NotFoundResponse("Enrollment");
            return OkResponse(result, "Enrollment updated successfully");
        }

        /// <summary>Delete an enrollment by ID. Requires Admin role.</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteEnrollment([FromRoute] int id)
        {
            if (!await _svc.DeleteEnrollmentAsync(id)) return NotFoundResponse("Enrollment");
            return NoContent();
        }
    }
}
