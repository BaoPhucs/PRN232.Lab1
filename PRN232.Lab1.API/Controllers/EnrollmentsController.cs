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
    /// <summary>Manages enrollment resources.</summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;
        public EnrollmentsController(IEnrollmentService enrollmentService) { _enrollmentService = enrollmentService; }

        /// <summary>Get a paginated list of enrollments. Supports ?expand=student,course.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEnrollments([FromQuery] QueryRequest request)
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

                var resultBo = await _enrollmentService.GetEnrollmentsAsync(queryBo);
                var expandStudent = !string.IsNullOrEmpty(request.Expand) && request.Expand.Contains("student");
                var expandCourse = !string.IsNullOrEmpty(request.Expand) && request.Expand.Contains("course");

                var responseItems = resultBo.Items.Select(b => new EnrollmentResponse
                {
                    EnrollmentId = b.EnrollmentId,
                    StudentId = b.StudentId,
                    CourseId = b.CourseId,
                    EnrollDate = b.EnrollDate,
                    Status = b.Status,
                    Student = expandStudent && b.Student != null ? new StudentResponse
                    {
                        StudentId = b.Student.StudentId,
                        FullName = b.Student.FullName,
                        Email = b.Student.Email,
                        DateOfBirth = b.Student.DateOfBirth
                    } : null,
                    Course = expandCourse && b.Course != null ? new CourseResponse
                    {
                        CourseId = b.Course.CourseId,
                        CourseName = b.Course.CourseName,
                        SemesterId = b.Course.SemesterId,
                        Semester = b.Course.Semester != null ? new SemesterResponse
                        {
                            SemesterId = b.Course.Semester.SemesterId,
                            SemesterName = b.Course.Semester.SemesterName,
                            StartDate = b.Course.Semester.StartDate,
                            EndDate = b.Course.Semester.EndDate
                        } : null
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

        /// <summary>Get an enrollment by ID. Use ?expand=student,course.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEnrollmentById(int id, [FromQuery] string? expand = null, [FromQuery] string? fields = null)
        {
            try
            {
                var bo = await _enrollmentService.GetEnrollmentByIdAsync(id, expand ?? "");
                if (bo == null)
                    return NotFound(new ApiResponse<object> { Success = false, Message = "Enrollment not found", Errors = "Resource does not exist" });

                var expandStudent = !string.IsNullOrEmpty(expand) && expand.Contains("student");
                var expandCourse = !string.IsNullOrEmpty(expand) && expand.Contains("course");

                var response = new EnrollmentResponse
                {
                    EnrollmentId = bo.EnrollmentId,
                    StudentId = bo.StudentId,
                    CourseId = bo.CourseId,
                    EnrollDate = bo.EnrollDate,
                    Status = bo.Status,
                    Student = expandStudent && bo.Student != null ? new StudentResponse
                    {
                        StudentId = bo.Student.StudentId,
                        FullName = bo.Student.FullName,
                        Email = bo.Student.Email,
                        DateOfBirth = bo.Student.DateOfBirth
                    } : null,
                    Course = expandCourse && bo.Course != null ? new CourseResponse
                    {
                        CourseId = bo.Course.CourseId,
                        CourseName = bo.Course.CourseName,
                        SemesterId = bo.Course.SemesterId,
                        Semester = bo.Course.Semester != null ? new SemesterResponse
                        {
                            SemesterId = bo.Course.Semester.SemesterId,
                            SemesterName = bo.Course.Semester.SemesterName,
                            StartDate = bo.Course.Semester.StartDate,
                            EndDate = bo.Course.Semester.EndDate
                        } : null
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

        /// <summary>Enroll a student into a course.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateEnrollment([FromBody] CreateEnrollmentRequest request)
        {
            try
            {
                if (request.StudentId <= 0 || request.CourseId <= 0)
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = "Valid StudentId and CourseId are required"
                    });

                if (string.IsNullOrWhiteSpace(request.Status))
                    request.Status = "Studying";

                var bo = await _enrollmentService.CreateEnrollmentAsync(request);
                var response = new EnrollmentResponse
                {
                    EnrollmentId = bo.EnrollmentId,
                    StudentId = bo.StudentId,
                    CourseId = bo.CourseId,
                    EnrollDate = bo.EnrollDate,
                    Status = bo.Status
                };

                return CreatedAtAction(nameof(GetEnrollmentById), new { id = bo.EnrollmentId }, new ApiResponse<object>
                {
                    Success = true,
                    Message = "Enrollment created successfully",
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

        /// <summary>Update enrollment status or enroll date.</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateEnrollment(int id, [FromBody] UpdateEnrollmentRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new ApiResponse<object> { Success = false, Message = "Validation failed", Errors = "Request body is required" });

                var bo = await _enrollmentService.UpdateEnrollmentAsync(id, request);
                if (bo == null)
                    return NotFound(new ApiResponse<object> { Success = false, Message = "Enrollment not found", Errors = "Resource does not exist" });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Enrollment updated successfully",
                    Data = new EnrollmentResponse
                    {
                        EnrollmentId = bo.EnrollmentId,
                        StudentId = bo.StudentId,
                        CourseId = bo.CourseId,
                        EnrollDate = bo.EnrollDate,
                        Status = bo.Status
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

        /// <summary>Delete an enrollment by ID.</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            try
            {
                var deleted = await _enrollmentService.DeleteEnrollmentAsync(id);
                if (!deleted)
                    return NotFound(new ApiResponse<object> { Success = false, Message = "Enrollment not found", Errors = "Resource does not exist" });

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
