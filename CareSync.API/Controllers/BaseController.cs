using CareSync.Application.Common;
using CareSync.Application.Common.CareSync.Application.Common.CareSync.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace CareSync.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseController : ControllerBase
    {
        protected IActionResult HandleResult<T>(Result<T> result)
        {
            if (result.IsSuccess) return Ok(result.Data);

            return HandleError(result);
        }

        protected IActionResult HandleResult(Result result)
        {
            if (result.IsSuccess) return NoContent();

            return HandleError(result);
        }

        private IActionResult HandleError(Result result)
        {
            return result.ErrorType switch
            {
                ErrorType.Validation => BadRequest(result.Error),
                ErrorType.NotFound => NotFound(result.Error),
                ErrorType.Conflict => Conflict(result.Error),
                ErrorType.Unauthorized => Unauthorized(result.Error),
                ErrorType.Forbidden => StatusCode(403, result.Error),
                _ => StatusCode(500, "An unexpected error occurred")
            };
        }
    }
}