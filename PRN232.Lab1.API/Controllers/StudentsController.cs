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
    /// <summary>Manages student resources.</summary>
    public class StudentsController : BaseApiController
    {
        private readonly IStudentService _svc;
        public StudentsController(IStudentService svc) => _svc = svc;

        /// <summary>Get a paginated list of students. Supports ?search, ?sort, ?page, ?size, ?fields, ?expand=enrollments.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStudents([FromQuery] QueryRequest request)
        {
            var result = await _svc.GetStudentsAsync(request);
            return OkPaged(FieldSelector.SelectFieldsForList(result.Items, request.Fields), request, result.TotalItems);
        }

        /// <summary>Get a student by ID. Use ?expand=enrollments to include related data.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStudentById(int id, [FromQuery] string? expand = null, [FromQuery] string? fields = null)
        {
            var result = await _svc.GetStudentByIdAsync(id, expand ?? "");
            if (result == null) return NotFoundResponse("Student");
            return OkResponse(FieldSelector.SelectFields(result, fields ?? ""));
        }

        /// <summary>Create a new student.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email))
                return BadRequestResponse("FullName and Email are required");

            var result = await _svc.CreateStudentAsync(request);
            return CreatedResponse(nameof(GetStudentById), new { id = result.StudentId }, result, "Student created successfully");
        }

        /// <summary>Update an existing student. Only provided fields are updated.</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentRequest request)
        {
            var result = await _svc.UpdateStudentAsync(id, request);
            if (result == null) return NotFoundResponse("Student");
            return OkResponse(result, "Student updated successfully");
        }

        /// <summary>Delete a student by ID.</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            if (!await _svc.DeleteStudentAsync(id)) return NotFoundResponse("Student");
            return NoContent();
        }

        /// <summary>Get all enrollments of a student. Supports ?search, ?sort=enrolldate|status, ?page, ?size, ?fields, ?expand=course,semester.</summary>
        [HttpGet("{id}/enrollments")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEnrollmentsByStudent(int id, [FromQuery] QueryRequest query)
        {
            var result = await _svc.GetEnrollmentsByStudentAsync(id, query);
            if (result == null) return NotFoundResponse("Student");
            return OkPaged(FieldSelector.SelectFieldsForList(result.Items, query.Fields), query, result.TotalItems);
        }

        /// <summary>Get all courses of a student. Supports ?search, ?sort=coursename, ?page, ?size, ?fields, ?expand=semester.</summary>
        [HttpGet("{id}/courses")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCoursesByStudent(int id, [FromQuery] QueryRequest query)
        {
            var result = await _svc.GetCoursesByStudentAsync(id, query);
            if (result == null) return NotFoundResponse("Student");
            return OkPaged(FieldSelector.SelectFieldsForList(result.Items, query.Fields), query, result.TotalItems);
        }
    }
}
