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
    /// <summary>Manages student resources.</summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        /// <summary>Get a paginated list of students.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStudents([FromQuery] QueryRequest request)
        {
            try
            {
                var queryBo = new QueryBo
                {
                    Search = request.Search,
                    Sort = request.Sort,
                    Page = request.Page > 0 ? request.Page : 1,
                    Size = request.Size > 0 ? request.Size : 10,
                    Expand = request.Expand,
                    Fields = request.Fields
                };

                var resultBo = await _studentService.GetStudentsAsync(queryBo);
                var expandEnrollments = !string.IsNullOrEmpty(request.Expand) && request.Expand.Contains("enrollments");

                var responseItems = resultBo.Items.Select(b => new StudentResponse
                {
                    StudentId = b.StudentId,
                    FullName = b.FullName,
                    Email = b.Email,
                    DateOfBirth = b.DateOfBirth,
                    Enrollments = expandEnrollments && b.Enrollments != null
                        ? b.Enrollments.Select(e => new EnrollmentResponse
                        {
                            EnrollmentId = e.EnrollmentId,
                            StudentId = e.StudentId,
                            CourseId = e.CourseId,
                            Status = e.Status,
                            EnrollDate = e.EnrollDate,
                            Course = e.Course != null ? new CourseResponse
                            {
                                CourseId = e.Course.CourseId,
                                CourseName = e.Course.CourseName,
                                SemesterId = e.Course.SemesterId
                            } : null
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

        /// <summary>Get a student by ID. Use ?expand=enrollments to include related data.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStudentById(int id, [FromQuery] string? expand = null, [FromQuery] string? fields = null)
        {
            try
            {
                var bo = await _studentService.GetStudentByIdAsync(id, expand ?? "");

                if (bo == null)
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Student not found",
                        Errors = "Resource does not exist"
                    });

                var expandEnrollments = !string.IsNullOrEmpty(expand) && expand.Contains("enrollments");

                var response = new StudentResponse
                {
                    StudentId = bo.StudentId,
                    FullName = bo.FullName,
                    Email = bo.Email,
                    DateOfBirth = bo.DateOfBirth,
                    Enrollments = expandEnrollments && bo.Enrollments != null
                        ? bo.Enrollments.Select(e => new EnrollmentResponse
                        {
                            EnrollmentId = e.EnrollmentId,
                            StudentId = e.StudentId,
                            CourseId = e.CourseId,
                            Status = e.Status,
                            EnrollDate = e.EnrollDate,
                            Course = e.Course != null ? new CourseResponse
                            {
                                CourseId = e.Course.CourseId,
                                CourseName = e.Course.CourseName,
                                SemesterId = e.Course.SemesterId
                            } : null
                        }).ToList()
                        : null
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

        /// <summary>Create a new student.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email))
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = "FullName and Email are required"
                    });

                var bo = await _studentService.CreateStudentAsync(request);
                var response = new StudentResponse
                {
                    StudentId = bo.StudentId,
                    FullName = bo.FullName,
                    Email = bo.Email,
                    DateOfBirth = bo.DateOfBirth
                };

                return CreatedAtAction(nameof(GetStudentById), new { id = bo.StudentId }, new ApiResponse<object>
                {
                    Success = true,
                    Message = "Student created successfully",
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

        /// <summary>Update an existing student. Only provided fields are updated.</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = "Request body is required"
                    });

                var bo = await _studentService.UpdateStudentAsync(id, request);
                if (bo == null)
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Student not found",
                        Errors = "Resource does not exist"
                    });

                var response = new StudentResponse
                {
                    StudentId = bo.StudentId,
                    FullName = bo.FullName,
                    Email = bo.Email,
                    DateOfBirth = bo.DateOfBirth
                };

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Student updated successfully",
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

        /// <summary>Delete a student by ID.</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                var deleted = await _studentService.DeleteStudentAsync(id);
                if (!deleted)
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Student not found",
                        Errors = "Resource does not exist"
                    });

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
