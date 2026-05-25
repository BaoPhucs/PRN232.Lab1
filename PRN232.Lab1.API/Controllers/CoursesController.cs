using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN232.Lab1.API.Helpers;
using PRN232.Lab1.Services.Interfaces;
using PRN232.Lab1.Services.Models.Request;
using PRN232.Lab1.Services.Models.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PRN232.Lab1.API.Controllers
{
    /// <summary>Manages course resources.</summary>
    public class CoursesController : BaseApiController
    {
        private readonly ICourseService _svc;
        public CoursesController(ICourseService svc) => _svc = svc;

        /// <summary>Get a paginated list of courses. Supports ?search, ?sort, ?page, ?size, ?fields, ?expand=semester,enrollments.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCourses([FromQuery] QueryRequest request)
        {
            var result = await _svc.GetCoursesAsync(request);
            return OkPaged(FieldSelector.SelectFieldsForList(result.Items, request.Fields), request, result.TotalItems);
        }

        /// <summary>Get a course by ID. Use ?expand=semester or ?expand=enrollments to include related data.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourseById(int id, [FromQuery] string? expand = null, [FromQuery] string? fields = null)
        {
            var result = await _svc.GetCourseByIdAsync(id, expand ?? "");
            if (result == null) return NotFoundResponse("Course");
            return OkResponse(FieldSelector.SelectFields(result, fields ?? ""));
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
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] UpdateCourseRequest request)
        {
            var result = await _svc.UpdateCourseAsync(id, request);
            if (result == null) return NotFoundResponse("Course");
            return OkResponse(result, "Course updated successfully");
        }

        /// <summary>Delete a course by ID.</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            if (!await _svc.DeleteCourseAsync(id)) return NotFoundResponse("Course");
            return NoContent();
        }

        /// <summary>Get all students of a course. Supports ?search, ?sort=fullname, ?page, ?size, ?fields.</summary>
        [HttpGet("{id}/students")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStudentsByCourse(int id, [FromQuery] QueryRequest query)
        {
            var result = await _svc.GetStudentsByCourseAsync(id, query);
            if (result == null) return NotFoundResponse("Course");
            return OkPaged(FieldSelector.SelectFieldsForList(result.Items, query.Fields), query, result.TotalItems);
        }

        /// <summary>Get all enrollments of a course. Supports ?search, ?sort=enrolldate|status, ?page, ?size, ?fields, ?expand=student.</summary>
        [HttpGet("{id}/enrollments")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEnrollmentsByCourse(int id, [FromQuery] QueryRequest query)
        {
            var result = await _svc.GetEnrollmentsByCourseAsync(id, query);
            if (result == null) return NotFoundResponse("Course");
            return OkPaged(FieldSelector.SelectFieldsForList(result.Items, query.Fields), query, result.TotalItems);
        }
    }
}
