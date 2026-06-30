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
    /// <summary>Manages course resources.</summary>
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Authorize]
    public class CoursesController : BaseApiController
    {
        private readonly ICourseService _svc;
        public CoursesController(ICourseService svc) => _svc = svc;

        /// <summary>Get a paginated list of courses. Supports ?search, ?sort, ?page, ?size, ?fields, ?expand=semester,enrollments.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<CourseResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCourses([FromQuery] QueryRequest request)
        {
            var result = await _svc.GetCoursesAsync(request);
            return OkPagedWithFields(result.Items, request.Fields, request, result.TotalItems);
        }

        /// <summary>Get a course by ID. Use ?expand=semester or ?expand=enrollments, ?fields to select specific fields.</summary>
        [HttpGet("{id:int}", Name = "GetCourseById")]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourseById([FromRoute] int id, [FromQuery] string? expand = null, [FromQuery] string? fields = null)
        {
            var result = await _svc.GetCourseByIdAsync(id, expand ?? "");
            if (result == null) return NotFoundResponse("Course");
            return OkResponseWithFields(result, fields);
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
            return CreatedResponse(nameof(GetCourseById), new { id = result.CourseId, version = "1.0" }, result, "Course created successfully");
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

        /// <summary>Get all students enrolled in a course (hydrated via gRPC from Student Service). Supports ?page, ?size, ?fields.</summary>
        [HttpGet("{id:int}/students")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<StudentResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStudentsByCourse([FromRoute] int id, [FromQuery] QueryRequest query)
        {
            var result = await _svc.GetStudentsByCourseAsync(id, query);
            if (result == null) return NotFoundResponse("Course");
            return OkPagedWithFields(result.Items, query.Fields, query, result.TotalItems);
        }

        /// <summary>Get all enrollments of a course. Supports ?search, ?sort=enrolldate|status, ?page, ?size, ?fields, ?expand=student.</summary>
        [HttpGet("{id:int}/enrollments")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<EnrollmentResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEnrollmentsByCourse([FromRoute] int id, [FromQuery] QueryRequest query)
        {
            var result = await _svc.GetEnrollmentsByCourseAsync(id, query);
            if (result == null) return NotFoundResponse("Course");
            return OkPagedWithFields(result.Items, query.Fields, query, result.TotalItems);
        }
    }
}
