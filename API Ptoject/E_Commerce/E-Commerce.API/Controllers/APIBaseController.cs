using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.Application.Common;
using System.Collections;
using System.Security.Claims;
namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class APIBaseController : ControllerBase
    {
        public static ActionResult<T> ToActionResult<T>(Result<T> results)
        {
            if (results.IsSuccess) return new OkObjectResult(results.data);
            else
            {
                return ToProblem(results.Errors);
            }
        }
        public static ActionResult ToActionResult(Result result)
        {
            if (result.IsSuccess) return new OkResult();
            else
            {
                return ToProblem(result.Errors);
            }
        }
        protected static ObjectResult ToProblem(IReadOnlyList<Error> errors)
        {
            var firstError = errors[0];
            var statuesCode = firstError.errorType switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Confilct => StatusCodes.Status409Conflict,
                ErrorType.UnAuthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError

            };

            var problem = new ProblemDetails
            {
                Status = statuesCode,
                Title = firstError.code,
                Detail = firstError.Description,
                Extensions = { ["errors"] = errors}
            };

            return new ObjectResult(problem) { StatusCode= statuesCode};
        }


        protected string GetEmailFromClaimsPrinciple()
        {
            return User.FindFirstValue(ClaimTypes.Email);
        }
    }
}
