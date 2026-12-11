using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Services;

namespace TaskManagerApi.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    // TEMPORARY (Day 2-3): hardcoded user id for testing.
    // Day 4: replaced by the UserId claim from the validated JWT.
    protected int CurrentUserId => 1;

    protected IActionResult Failure(ServiceResult result) => result.Status switch
    {
        ResultStatus.NotFound => NotFound(new { message = result.Error }),
        ResultStatus.Forbidden => StatusCode(StatusCodes.Status403Forbidden, new { message = result.Error }),
        _ => BadRequest(new { message = result.Error })
    };
}