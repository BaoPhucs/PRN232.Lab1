using Microsoft.AspNetCore.Mvc;
using PRN232.Lab1.Services.Models.Request;
using PRN232.Lab1.Services.Models.Response;

namespace PRN232.Lab1.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult OkResponse<T>(T data, string message = "Request processed successfully")
            => Ok(new ApiResponse<T> { Success = true, Message = message, Data = data });

        protected IActionResult OkPaged<T>(IEnumerable<T> items, QueryRequest request, int totalItems)
        {
            var page = request.Page > 0 ? request.Page : 1;
            var size = request.Size > 0 ? request.Size : 10;
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Request processed successfully",
                Data = new
                {
                    Items = items,
                    Pagination = new PaginationMetadata { Page = page, PageSize = size, TotalItems = totalItems }
                }
            });
        }

        protected IActionResult CreatedResponse<T>(string actionName, object routeValues, T data, string message = "Created successfully")
            => CreatedAtAction(actionName, routeValues, new ApiResponse<T> { Success = true, Message = message, Data = data });

        protected IActionResult NotFoundResponse(string resource)
            => NotFound(new ApiResponse<object> { Success = false, Message = $"{resource} not found", Errors = "Resource does not exist" });

        protected IActionResult BadRequestResponse(string error)
            => BadRequest(new ApiResponse<object> { Success = false, Message = "Validation failed", Errors = error });
    }
}
