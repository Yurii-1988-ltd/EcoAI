using EcoAI.Domain;
using Microsoft.AspNetCore.Mvc;

namespace EcoAI.Api.Controllers;

[ApiController]
public abstract class ApiController : ControllerBase
{
    protected ActionResult<T> HandleResult<T>(Result<T> result)
    {
        if (result.IsFailure)
            return HandleFailure<T>(result.Error);

        return Ok(result.Value);
    }

    protected ActionResult<TResponse> HandleResult<TValue, TResponse>(
        Result<TValue> result,
        Func<TValue, TResponse> mapper)
    {
        if (result.IsFailure)
            return HandleFailure<TResponse>(result.Error);

        return Ok(mapper(result.Value));
    }

    protected IActionResult HandleResult(Result result)
    {
        if (result.IsFailure)
            return HandleFailure(result.Error);

        return NoContent();
    }

    private ObjectResult HandleFailure<T>(Error error)
    {
        return StatusCode(GetStatusCode(error.Type), new
        {
            error.Code,
            error.Description
        });
    }

    private ObjectResult HandleFailure(Error error)
    {
        return StatusCode(GetStatusCode(error.Type), new
        {
            error.Code,
            error.Description
        });
    }

    private static int GetStatusCode(ErrorType type)
    {
        return type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Problem => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        };
    }
}