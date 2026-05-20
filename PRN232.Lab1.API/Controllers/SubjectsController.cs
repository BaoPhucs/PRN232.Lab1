using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN232.Lab1.API.Helpers;
using PRN232.Lab1.Services.Interfaces;
using PRN232.Lab1.Services.Models.Request;
using PRN232.Lab1.Services.Models.Response;
using System.Threading.Tasks;

namespace PRN232.Lab1.API.Controllers
{
    /// <summary>Manages subject resources.</summary>
    public class SubjectsController : BaseApiController
    {
        private readonly ISubjectService _svc;
        public SubjectsController(ISubjectService svc) => _svc = svc;

        /// <summary>Get a paginated list of subjects. Supports ?search, ?sort, ?page, ?size, ?fields.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSubjects([FromQuery] QueryRequest request)
        {
            var result = await _svc.GetSubjectsAsync(request);
            return OkPaged(FieldSelector.SelectFieldsForList(result.Items, request.Fields), request, result.TotalItems);
        }

        /// <summary>Get a subject by ID. Supports ?fields for field selection.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSubjectById(int id, [FromQuery] string? fields = null)
        {
            var result = await _svc.GetSubjectByIdAsync(id);
            if (result == null) return NotFoundResponse("Subject");
            return OkResponse(FieldSelector.SelectFields(result, fields ?? ""));
        }

        /// <summary>Create a new subject.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSubject([FromBody] CreateSubjectRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SubjectCode) || string.IsNullOrWhiteSpace(request.SubjectName))
                return BadRequestResponse("SubjectCode and SubjectName are required");
            if (request.Credit <= 0)
                return BadRequestResponse("Credit must be greater than 0");

            var result = await _svc.CreateSubjectAsync(request);
            return CreatedResponse(nameof(GetSubjectById), new { id = result.SubjectId }, result, "Subject created successfully");
        }

        /// <summary>Update an existing subject. Only provided fields are updated.</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSubject(int id, [FromBody] UpdateSubjectRequest request)
        {
            var result = await _svc.UpdateSubjectAsync(id, request);
            if (result == null) return NotFoundResponse("Subject");
            return OkResponse(result, "Subject updated successfully");
        }

        /// <summary>Delete a subject by ID.</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            if (!await _svc.DeleteSubjectAsync(id)) return NotFoundResponse("Subject");
            return NoContent();
        }
    }
}
