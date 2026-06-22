using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using PRN232.Lab2.API.Helpers;
using PRN232.Lab2.Services.Models.Request;
using PRN232.Lab2.Services.Models.Response;

namespace PRN232.Lab2.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Produces("application/json", "application/xml")]
    public abstract class BaseApiController : ControllerBase
    {
        /// <summary>
        /// True when the client explicitly requested XML. Field selection (?fields=) returns a
        /// dynamic ExpandoObject which the XmlSerializer cannot serialize, so callers must skip
        /// field filtering and return the fully-typed object when this is true.
        /// </summary>
        protected bool WantsXml()
            => Request.Headers.Accept.Any(a => a != null && a.Contains("application/xml", StringComparison.OrdinalIgnoreCase));

        protected IActionResult OkResponse<T>(T data, string message = "Request processed successfully")
            => Ok(new ApiResponse<T> { Success = true, Message = message, Data = data });

        /// <summary>Get response, honoring ?fields= field selection for JSON (XML always returns full object).</summary>
        protected IActionResult OkResponseWithFields<T>(T data, string? fields, string message = "Request processed successfully")
        {
            if (!string.IsNullOrWhiteSpace(fields) && !WantsXml())
                return Ok(new ApiResponse<object> { Success = true, Message = message, Data = FieldSelector.SelectFields(data, fields) });
            return Ok(new ApiResponse<T> { Success = true, Message = message, Data = data });
        }

        protected IActionResult OkPaged<T>(IEnumerable<T> items, QueryRequest request, int totalItems)
        {
            var page = request.Page > 0 ? request.Page : 1;
            var size = request.Size > 0 ? request.Size : 10;
            return Ok(new ApiResponse<PagedResponse<T>>
            {
                Success = true,
                Message = "Request processed successfully",
                Data = new PagedResponse<T>
                {
                    Items = items.ToList(),
                    Pagination = new PaginationMetadata { Page = page, PageSize = size, TotalItems = totalItems }
                }
            });
        }

        /// <summary>Paged response, honoring ?fields= field selection for JSON (XML always returns full objects).</summary>
        protected IActionResult OkPagedWithFields<T>(IEnumerable<T> items, string? fields, QueryRequest request, int totalItems)
        {
            if (!string.IsNullOrWhiteSpace(fields) && !WantsXml())
                return OkPaged(FieldSelector.SelectFieldsForList(items, fields), request, totalItems);
            return OkPaged(items, request, totalItems);
        }

        protected IActionResult CreatedResponse<T>(string actionName, object routeValues, T data, string message = "Created successfully")
            => CreatedAtAction(actionName, routeValues, new ApiResponse<T> { Success = true, Message = message, Data = data });

        protected IActionResult NotFoundResponse(string resource)
            => NotFound(new ApiResponse<object> { Success = false, Message = $"{resource} not found", Errors = "Resource does not exist" });

        protected IActionResult BadRequestResponse(string error)
            => BadRequest(new ApiResponse<object> { Success = false, Message = "Validation failed", Errors = error });
    }
}
