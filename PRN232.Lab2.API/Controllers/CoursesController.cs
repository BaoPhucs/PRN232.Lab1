using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN232.Lab2.Services.Interfaces;
using PRN232.Lab2.Services.Models.Request;
using PRN232.Lab2.Services.Models.Response;
using System.Threading.Tasks;

namespace PRN232.Lab2.API.Controllers
{
    /// <summary>Manages course resources.</summary>
    [ApiVersion("1.0")]
    [Authorize]
    public class CoursesController : BaseApiController
    {
        private readonly ICourseService _svc;
        public CoursesController(ICourseService svc) => _svc = svc;

        /// <summary>Get a paginated list of courses. Supports ?search, ?sort, ?page, ?size, ?expand=semester,enrollments.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<CourseResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCourses([FromQuery] QueryRequest request)
        {
            var result = await _svc.GetCoursesAsync(request);
            return OkPaged(result.Items, request, result.TotalItems);
        }

        /// <summary>Get a course by ID. Use ?expand=semester or ?expand=enrollments to include related data.</summary>
        [HttpGet("{id:int}", Name = "GetCourseById")]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourseById([FromRoute] int id, [FromQuery] string? expand = null)
        {
            var result = await _svc.GetCourseByIdAsync(id, expand ?? "");
            if (result == null) return NotFoundResponse("Course");
            return OkResponse(result);
        }

        /// <summary>Create a new course.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CourseName) || request.SemesterId <= 0)
                return BadRequestResponse("CourseName and a valid SemesterId are required");

            var result = await _svc.CreateCourseAsync(request);
            return CreatedResponse(nameof(GetCourseById), new { id = result.CourseId }, result, "Course created successfully");
        }

        /// <summary>Update an existing course. Only provided fields are updated.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCourse([FromRoute] int id, [FromBody] UpdateCourseRequest request)
        {
            var result = await _svc.UpdateCourseAsync(id, request);
            if (result == null) return NotFoundResponse("Course");
            return OkResponse(result, "Course updated successfully");
        }

        /// <summary>Delete a course by ID. Requires Admin role.</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCourse([FromRoute] int id)
        {
            if (!await _svc.DeleteCourseAsync(id)) return NotFoundResponse("Course");
            return NoContent();
        }

        /// <summary>Get all students of a course. Supports ?search, ?sort=fullname, ?page, ?size.</summary>
        [HttpGet("{id:int}/students")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<StudentResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStudentsByCourse([FromRoute] int id, [FromQuery] QueryRequest query)
        {
            var result = await _svc.GetStudentsByCourseAsync(id, query);
            if (result == null) return NotFoundResponse("Course");
            return OkPaged(result.Items, query, result.TotalItems);
        }

        /// <summary>Get all enrollments of a course. Supports ?search, ?sort=enrolldate|status, ?page, ?size, ?expand=student.</summary>
        [HttpGet("{id:int}/enrollments")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<EnrollmentResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEnrollmentsByCourse([FromRoute] int id, [FromQuery] QueryRequest query)
        {
            var result = await _svc.GetEnrollmentsByCourseAsync(id, query);
            if (result == null) return NotFoundResponse("Course");
            return OkPaged(result.Items, query, result.TotalItems);
        }
    }
}
