using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN232.Lab1.API.Helpers;
using PRN232.Lab1.Services.Interfaces;
using PRN232.Lab1.Services.Models.Business;
using PRN232.Lab1.Services.Models.Request;
using PRN232.Lab1.Services.Models.Response;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.Lab1.API.Controllers
{
    /// <summary>Manages subject resources.</summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectService _subjectService;

        public SubjectsController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        /// <summary>Get a paginated list of subjects.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSubjects([FromQuery] QueryRequest request)
        {
            try
            {
                var queryBo = new QueryBo
                {
                    Search = request.Search,
                    Sort = request.Sort,
                    Page = request.Page > 0 ? request.Page : 1,
                    Size = request.Size > 0 ? request.Size : 10,
                    Fields = request.Fields,
                    Expand = request.Expand
                };

                var resultBo = await _subjectService.GetSubjectsAsync(queryBo);

                var responseItems = resultBo.Items.Select(b => new SubjectResponse
                {
                    SubjectId = b.SubjectId,
                    SubjectCode = b.SubjectCode,
                    SubjectName = b.SubjectName,
                    Credit = b.Credit
                });

                var finalData = FieldSelector.SelectFieldsForList(responseItems, request.Fields);

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Request processed successfully",
                    Data = new
                    {
                        Items = finalData,
                        Pagination = new PaginationMetadata
                        {
                            Page = queryBo.Page,
                            PageSize = queryBo.Size,
                            TotalItems = resultBo.TotalItems
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while processing your request",
                    Errors = ex.Message
                });
            }
        }

        /// <summary>Get a subject by ID.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSubjectById(int id, [FromQuery] string? fields = null)
        {
            try
            {
                var bo = await _subjectService.GetSubjectByIdAsync(id);

                if (bo == null)
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Subject not found",
                        Errors = "Resource does not exist"
                    });

                var response = new SubjectResponse
                {
                    SubjectId = bo.SubjectId,
                    SubjectCode = bo.SubjectCode,
                    SubjectName = bo.SubjectName,
                    Credit = bo.Credit
                };

                var finalData = FieldSelector.SelectFields(response, fields ?? "");

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Request processed successfully",
                    Data = finalData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while processing your request",
                    Errors = ex.Message
                });
            }
        }

        /// <summary>Create a new subject.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateSubject([FromBody] CreateSubjectRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.SubjectCode) || string.IsNullOrWhiteSpace(request.SubjectName))
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = "SubjectCode and SubjectName are required"
                    });

                if (request.Credit <= 0)
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = "Credit must be greater than 0"
                    });

                var bo = await _subjectService.CreateSubjectAsync(request);
                var response = new SubjectResponse
                {
                    SubjectId = bo.SubjectId,
                    SubjectCode = bo.SubjectCode,
                    SubjectName = bo.SubjectName,
                    Credit = bo.Credit
                };

                return CreatedAtAction(nameof(GetSubjectById), new { id = bo.SubjectId }, new ApiResponse<object>
                {
                    Success = true,
                    Message = "Subject created successfully",
                    Data = response
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while processing your request",
                    Errors = ex.Message
                });
            }
        }

        /// <summary>Update an existing subject.</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateSubject(int id, [FromBody] UpdateSubjectRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new ApiResponse<object> { Success = false, Message = "Validation failed", Errors = "Request body is required" });

                var bo = await _subjectService.UpdateSubjectAsync(id, request);
                if (bo == null)
                    return NotFound(new ApiResponse<object> { Success = false, Message = "Subject not found", Errors = "Resource does not exist" });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Subject updated successfully",
                    Data = new SubjectResponse
                    {
                        SubjectId = bo.SubjectId,
                        SubjectCode = bo.SubjectCode,
                        SubjectName = bo.SubjectName,
                        Credit = bo.Credit
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while processing your request",
                    Errors = ex.Message
                });
            }
        }

        /// <summary>Delete a subject by ID.</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            try
            {
                var deleted = await _subjectService.DeleteSubjectAsync(id);
                if (!deleted)
                    return NotFound(new ApiResponse<object> { Success = false, Message = "Subject not found", Errors = "Resource does not exist" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while processing your request",
                    Errors = ex.Message
                });
            }
        }
    }
}
