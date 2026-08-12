using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.Common;

namespace TaskBoard.Api.Controllers;

[ApiController]
public abstract class BaseController : ControllerBase
{
    protected ActionResult AssertResponse(ApiResponse response) => response.Status switch
    {
        ResponseStatus.NoContent => NoContent(),
        ResponseStatus.NotFound => NotFound(response),
        ResponseStatus.BadRequest => BadRequest(response),
        ResponseStatus.Conflict => Conflict(response),
        ResponseStatus.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, response),
        ResponseStatus.Error => StatusCode(StatusCodes.Status500InternalServerError, response),
        _ => Ok(response)
    };

    protected ActionResult AssertResponse<T>(ApiResponse<T> response) => response.Status switch
    {
        ResponseStatus.Created => StatusCode(StatusCodes.Status201Created, response),
        ResponseStatus.NoContent => NoContent(),
        ResponseStatus.NotFound => NotFound(response),
        ResponseStatus.BadRequest => BadRequest(response),
        ResponseStatus.Conflict => Conflict(response),
        ResponseStatus.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, response),
        ResponseStatus.Error => StatusCode(StatusCodes.Status500InternalServerError, response),
        _ => Ok(response)
    };

    protected ActionResult AssertResponse<T>(ApiResponse<T> response, string actionName, object? routeValues = null) =>
        response.Status == ResponseStatus.Created
            ? CreatedAtAction(actionName, routeValues, response)
            : AssertResponse(response);
}
