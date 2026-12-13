using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Services;

namespace TaskManagerApi.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    // The authenticated user's id, read from the validated JWT
    protected int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    protected IActionResult Failure(ServiceResult result) => result.Status switch
    {
        ResultStatus.NotFound => NotFound(new { message = result.Error }),
        ResultStatus.Forbidden => StatusCode(StatusCodes.Status403Forbidden, new { message = result.Error }),
        ResultStatus.Unauthorized => Unauthorized(new { message = result.Error }),
        _ => BadRequest(new { message = result.Error })
    };
}