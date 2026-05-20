using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN232.Lab1.API.Helpers;
using PRN232.Lab1.Services.Interfaces;
using PRN232.Lab1.Services.Models.Request;
using PRN232.Lab1.Services.Models.Response;
using System.Threading.Tasks;

namespace PRN232.Lab1.API.Controllers
{
    /// <summary>Manages enrollment resources.</summary>
    public class EnrollmentsController : BaseApiController
    {
        private readonly IEnrollmentService _svc;
        public EnrollmentsController(IEnrollmentService svc) => _svc = svc;

        /// <summary>Get a paginated list of enrollments. Supports ?search, ?sort, ?page, ?size, ?fields, ?expand=student,course.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEnrollments([FromQuery] QueryRequest request)
        {
            var result = await _svc.GetEnrollmentsAsync(request);
            return OkPaged(FieldSelector.SelectFieldsForList(result.Items, request.Fields), request, result.TotalItems);
        }

        /// <summary>Get an enrollment by ID. Use ?expand=student,course to include related data.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEnrollmentById(int id, [FromQuery] string? expand = null, [FromQuery] string? fields = null)
        {
            var result = await _svc.GetEnrollmentByIdAsync(id, expand ?? "");
            if (result == null) return NotFoundResponse("Enrollment");
            return OkResponse(FieldSelector.SelectFields(result, fields ?? ""));
        }

        /// <summary>Enroll a student into a course.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateEnrollment([FromBody] CreateEnrollmentRequest request)
        {
            if (request.StudentId <= 0 || request.CourseId <= 0)
                return BadRequestResponse("Valid StudentId and CourseId are required");
            if (string.IsNullOrWhiteSpace(request.Status))
                request.Status = "Studying";

            var result = await _svc.CreateEnrollmentAsync(request);
            return CreatedResponse(nameof(GetEnrollmentById), new { id = result.EnrollmentId }, result, "Enrollment created successfully");
        }

        /// <summary>Update enrollment status or enroll date.</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateEnrollment(int id, [FromBody] UpdateEnrollmentRequest request)
        {
            var result = await _svc.UpdateEnrollmentAsync(id, request);
            if (result == null) return NotFoundResponse("Enrollment");
            return OkResponse(result, "Enrollment updated successfully");
        }

        /// <summary>Delete an enrollment by ID.</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            if (!await _svc.DeleteEnrollmentAsync(id)) return NotFoundResponse("Enrollment");
            return NoContent();
        }
    }
}
