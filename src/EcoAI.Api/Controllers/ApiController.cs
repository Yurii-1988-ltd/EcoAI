using EcoAI.Domain;
using Microsoft.AspNetCore.Mvc;

namespace EcoAI.Api.Controllers;

/// <summary>
/// Provides common API response handling for controllers.
/// </summary>
[ApiController]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
[ProducesResponseType(StatusCodes.Status409Conflict)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public abstract class ApiController : ControllerBase
{
    /// <summary>
    /// Handles a result and returns its value or the corresponding error response.
    /// </summary>
    protected ActionResult<T> HandleResult<T>(Result<T> result)
    {
        if (result.IsFailure)
        {
            return HandleFailure<T>(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Handles a result, maps its value, and returns the mapped response.
    /// </summary>
    protected ActionResult<TResponse> HandleResult<TValue, TResponse>(
        Result<TValue> result,
        Func<TValue, TResponse> mapper)
    {
        if (result.IsFailure)
        {
            return HandleFailure<TResponse>(result.Error);
        }

        return Ok(mapper(result.Value));
    }

    /// <summary>
    /// Handles a result without a response value.
    /// </summary>
    protected IActionResult HandleResult(Result result)
    {
        if (result.IsFailure)
        {
            return HandleFailure(result.Error);
        }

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