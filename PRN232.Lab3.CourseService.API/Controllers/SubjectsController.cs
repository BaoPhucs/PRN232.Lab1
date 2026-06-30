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
    /// <summary>Manages subject resources.</summary>
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Authorize]
    public class SubjectsController : BaseApiController
    {
        private readonly ISubjectService _svc;
        public SubjectsController(ISubjectService svc) => _svc = svc;

        /// <summary>Get a paginated list of subjects. Supports ?search, ?sort, ?page, ?size, ?fields.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<SubjectResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSubjects([FromQuery] QueryRequest request)
        {
            var result = await _svc.GetSubjectsAsync(request);
            return OkPagedWithFields(result.Items, request.Fields, request, result.TotalItems);
        }

        /// <summary>Get a subject by ID. Supports ?fields to select specific fields.</summary>
        [HttpGet("{id:int}", Name = "GetSubjectById")]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSubjectById([FromRoute] int id, [FromQuery] string? fields = null)
        {
            var result = await _svc.GetSubjectByIdAsync(id);
            if (result == null) return NotFoundResponse("Subject");
            return OkResponseWithFields(result, fields);
        }

        /// <summary>Create a new subject.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSubject([FromBody] CreateSubjectRequest request)
        {
            var result = await _svc.CreateSubjectAsync(request);
            return CreatedResponse(nameof(GetSubjectById), new { id = result.SubjectId, version = "1.0" }, result, "Subject created successfully");
        }

        /// <summary>Update an existing subject. Only provided fields are updated.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSubject([FromRoute] int id, [FromBody] UpdateSubjectRequest request)
        {
            var result = await _svc.UpdateSubjectAsync(id, request);
            if (result == null) return NotFoundResponse("Subject");
            return OkResponse(result, "Subject updated successfully");
        }

        /// <summary>Delete a subject by ID. Requires Admin role.</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSubject([FromRoute] int id)
        {
            if (!await _svc.DeleteSubjectAsync(id)) return NotFoundResponse("Subject");
            return NoContent();
        }
    }
}
