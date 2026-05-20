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
    /// <summary>Manages course resources.</summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;
        public CoursesController(ICourseService courseService) { _courseService = courseService; }

        /// <summary>Get a paginated list of courses. Supports ?expand=semester,enrollments.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCourses([FromQuery] QueryRequest request)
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

                var resultBo = await _courseService.GetCoursesAsync(queryBo);
                var expandSemester = !string.IsNullOrEmpty(request.Expand) && request.Expand.Contains("semester");

                var responseItems = resultBo.Items.Select(b => new CourseResponse
                {
                    CourseId = b.CourseId,
                    CourseName = b.CourseName,
                    SemesterId = b.SemesterId,
                    Semester = expandSemester && b.Semester != null ? new SemesterResponse
                    {
                        SemesterId = b.Semester.SemesterId,
                        SemesterName = b.Semester.SemesterName,
                        StartDate = b.Semester.StartDate,
                        EndDate = b.Semester.EndDate
                    } : null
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

        /// <summary>Get a course by ID. Use ?expand=semester or ?expand=enrollments.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCourseById(int id, [FromQuery] string? expand = null, [FromQuery] string? fields = null)
        {
            try
            {
                var bo = await _courseService.GetCourseByIdAsync(id, expand ?? "");
                if (bo == null)
                    return NotFound(new ApiResponse<object> { Success = false, Message = "Course not found", Errors = "Resource does not exist" });

                var expandSemester = !string.IsNullOrEmpty(expand) && expand.Contains("semester");

                var response = new CourseResponse
                {
                    CourseId = bo.CourseId,
                    CourseName = bo.CourseName,
                    SemesterId = bo.SemesterId,
                    Semester = expandSemester && bo.Semester != null ? new SemesterResponse
                    {
                        SemesterId = bo.Semester.SemesterId,
                        SemesterName = bo.Semester.SemesterName,
                        StartDate = bo.Semester.StartDate,
                        EndDate = bo.Semester.EndDate
                    } : null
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

        /// <summary>Create a new course.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.CourseName) || request.SemesterId <= 0)
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = "CourseName and a valid SemesterId are required"
                    });

                var bo = await _courseService.CreateCourseAsync(request);
                var response = new CourseResponse { CourseId = bo.CourseId, CourseName = bo.CourseName, SemesterId = bo.SemesterId };

                return CreatedAtAction(nameof(GetCourseById), new { id = bo.CourseId }, new ApiResponse<object>
                {
                    Success = true,
                    Message = "Course created successfully",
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

        /// <summary>Update an existing course.</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] UpdateCourseRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new ApiResponse<object> { Success = false, Message = "Validation failed", Errors = "Request body is required" });

                var bo = await _courseService.UpdateCourseAsync(id, request);
                if (bo == null)
                    return NotFound(new ApiResponse<object> { Success = false, Message = "Course not found", Errors = "Resource does not exist" });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Course updated successfully",
                    Data = new CourseResponse { CourseId = bo.CourseId, CourseName = bo.CourseName, SemesterId = bo.SemesterId }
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

        /// <summary>Delete a course by ID.</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            try
            {
                var deleted = await _courseService.DeleteCourseAsync(id);
                if (!deleted)
                    return NotFound(new ApiResponse<object> { Success = false, Message = "Course not found", Errors = "Resource does not exist" });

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
