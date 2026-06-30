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
    /// <summary>Manages semester resources.</summary>
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Authorize]
    public class SemestersController : BaseApiController
    {
        private readonly ISemesterService _svc;
        public SemestersController(ISemesterService svc) => _svc = svc;

        /// <summary>Get a paginated list of semesters. Supports ?search, ?sort, ?page, ?size, ?fields, ?expand=courses.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<SemesterResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSemesters([FromQuery] QueryRequest request)
        {
            var result = await _svc.GetSemestersAsync(request);
            return OkPagedWithFields(result.Items, request.Fields, request, result.TotalItems);
        }

        /// <summary>Get a semester by ID. Use ?expand=courses, ?fields to select specific fields.</summary>
        [HttpGet("{id:int}", Name = "GetSemesterById")]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSemesterById([FromRoute] int id, [FromQuery] string? expand = null, [FromQuery] string? fields = null)
        {
            var result = await _svc.GetSemesterByIdAsync(id, expand ?? "");
            if (result == null) return NotFoundResponse("Semester");
            return OkResponseWithFields(result, fields);
        }

        /// <summary>Create a new semester.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSemester([FromBody] CreateSemesterRequest request)
        {
            var result = await _svc.CreateSemesterAsync(request);
            return CreatedResponse(nameof(GetSemesterById), new { id = result.SemesterId, version = "1.0" }, result, "Semester created successfully");
        }

        /// <summary>Update an existing semester. Only provided fields are updated.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSemester([FromRoute] int id, [FromBody] UpdateSemesterRequest request)
        {
            var result = await _svc.UpdateSemesterAsync(id, request);
            if (result == null) return NotFoundResponse("Semester");
            return OkResponse(result, "Semester updated successfully");
        }

        /// <summary>Delete a semester by ID. Requires Admin role.</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSemester([FromRoute] int id)
        {
            if (!await _svc.DeleteSemesterAsync(id)) return NotFoundResponse("Semester");
            return NoContent();
        }
    }
}
