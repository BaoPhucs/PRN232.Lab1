using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN232.Lab1.API.Helpers;
using PRN232.Lab1.Services.Interfaces;
using PRN232.Lab1.Services.Models.Request;
using PRN232.Lab1.Services.Models.Response;
using System.Threading.Tasks;

namespace PRN232.Lab1.API.Controllers
{
    /// <summary>Manages semester resources.</summary>
    public class SemestersController : BaseApiController
    {
        private readonly ISemesterService _svc;
        public SemestersController(ISemesterService svc) => _svc = svc;

        /// <summary>Get a paginated list of semesters. Supports ?search, ?sort, ?page, ?size, ?fields, ?expand=courses.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSemesters([FromQuery] QueryRequest request)
        {
            var result = await _svc.GetSemestersAsync(request);
            return OkPaged(FieldSelector.SelectFieldsForList(result.Items, request.Fields), request, result.TotalItems);
        }

        /// <summary>Get a semester by ID. Use ?expand=courses to include related courses.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSemesterById(int id, [FromQuery] string? expand = null, [FromQuery] string? fields = null)
        {
            var result = await _svc.GetSemesterByIdAsync(id, expand ?? "");
            if (result == null) return NotFoundResponse("Semester");
            return OkResponse(FieldSelector.SelectFields(result, fields ?? ""));
        }

        /// <summary>Create a new semester.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSemester([FromBody] CreateSemesterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SemesterName))
                return BadRequestResponse("SemesterName is required");
            if (request.EndDate <= request.StartDate)
                return BadRequestResponse("EndDate must be after StartDate");

            var result = await _svc.CreateSemesterAsync(request);
            return CreatedResponse(nameof(GetSemesterById), new { id = result.SemesterId }, result, "Semester created successfully");
        }

        /// <summary>Update an existing semester. Only provided fields are updated.</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSemester(int id, [FromBody] UpdateSemesterRequest request)
        {
            var result = await _svc.UpdateSemesterAsync(id, request);
            if (result == null) return NotFoundResponse("Semester");
            return OkResponse(result, "Semester updated successfully");
        }

        /// <summary>Delete a semester by ID.</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSemester(int id)
        {
            if (!await _svc.DeleteSemesterAsync(id)) return NotFoundResponse("Semester");
            return NoContent();
        }
    }
}
