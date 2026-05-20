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
    /// <summary>Manages semester resources.</summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class SemestersController : ControllerBase
    {
        private readonly ISemesterService _semesterService;
        public SemestersController(ISemesterService semesterService) { _semesterService = semesterService; }

        /// <summary>Get a paginated list of semesters. Supports ?expand=courses.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSemesters([FromQuery] QueryRequest request)
        {
            try
            {
                var queryBo = new QueryBo
                {
                    Search = request.Search,
                    Sort = request.Sort,
                    Page = request.Page > 0 ? request.Page : 1,
                    Size = request.Size > 0 ? request.Size : 10,
                    Expand = request.Expand
                };

                var resultBo = await _semesterService.GetSemestersAsync(queryBo);
                var expandCourses = !string.IsNullOrEmpty(request.Expand) && request.Expand.Contains("courses");

                var responseItems = resultBo.Items.Select(b => new SemesterResponse
                {
                    SemesterId = b.SemesterId,
                    SemesterName = b.SemesterName,
                    StartDate = b.StartDate,
                    EndDate = b.EndDate,
                    Courses = expandCourses && b.Courses != null
                        ? b.Courses.Select(c => new CourseResponse
                        {
                            CourseId = c.CourseId,
                            CourseName = c.CourseName,
                            SemesterId = c.SemesterId
                        }).ToList()
                        : null
                });

                var finalData = FieldSelector.SelectFieldsForList(responseItems, request.Fields);

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Request processed successfully",
                    Data = new
                    {
                        Items = finalData,
                        Pagination = new PaginationMetadata { Page = queryBo.Page, PageSize = queryBo.Size, TotalItems = resultBo.TotalItems }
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

        /// <summary>Get a semester by ID. Use ?expand=courses to include related courses.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSemesterById(int id, [FromQuery] string? expand = null, [FromQuery] string? fields = null)
        {
            try
            {
                var bo = await _semesterService.GetSemesterByIdAsync(id, expand ?? "");
                if (bo == null)
                    return NotFound(new ApiResponse<object> { Success = false, Message = "Semester not found", Errors = "Resource does not exist" });

                var expandCourses = !string.IsNullOrEmpty(expand) && expand.Contains("courses");

                var response = new SemesterResponse
                {
                    SemesterId = bo.SemesterId,
                    SemesterName = bo.SemesterName,
                    StartDate = bo.StartDate,
                    EndDate = bo.EndDate,
                    Courses = expandCourses && bo.Courses != null
                        ? bo.Courses.Select(c => new CourseResponse
                        {
                            CourseId = c.CourseId,
                            CourseName = c.CourseName,
                            SemesterId = c.SemesterId
                        }).ToList()
                        : null
                };

                var finalData = FieldSelector.SelectFields(response, fields ?? "");
                return Ok(new ApiResponse<object> { Success = true, Message = "Request processed successfully", Data = finalData });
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

        /// <summary>Create a new semester.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateSemester([FromBody] CreateSemesterRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.SemesterName))
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = "SemesterName is required"
                    });

                if (request.EndDate <= request.StartDate)
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = "EndDate must be after StartDate"
                    });

                var bo = await _semesterService.CreateSemesterAsync(request);
                var response = new SemesterResponse
                {
                    SemesterId = bo.SemesterId,
                    SemesterName = bo.SemesterName,
                    StartDate = bo.StartDate,
                    EndDate = bo.EndDate
                };

                return CreatedAtAction(nameof(GetSemesterById), new { id = bo.SemesterId }, new ApiResponse<object>
                {
                    Success = true,
                    Message = "Semester created successfully",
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

        /// <summary>Update an existing semester.</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateSemester(int id, [FromBody] UpdateSemesterRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new ApiResponse<object> { Success = false, Message = "Validation failed", Errors = "Request body is required" });

                var bo = await _semesterService.UpdateSemesterAsync(id, request);
                if (bo == null)
                    return NotFound(new ApiResponse<object> { Success = false, Message = "Semester not found", Errors = "Resource does not exist" });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Semester updated successfully",
                    Data = new SemesterResponse
                    {
                        SemesterId = bo.SemesterId,
                        SemesterName = bo.SemesterName,
                        StartDate = bo.StartDate,
                        EndDate = bo.EndDate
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

        /// <summary>Delete a semester by ID.</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteSemester(int id)
        {
            try
            {
                var deleted = await _semesterService.DeleteSemesterAsync(id);
                if (!deleted)
                    return NotFound(new ApiResponse<object> { Success = false, Message = "Semester not found", Errors = "Resource does not exist" });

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
