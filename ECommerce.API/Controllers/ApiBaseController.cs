using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiBaseController : ControllerBase
    {
        public static ActionResult<T> ToActionResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
            {
                return new OkObjectResult(result.Data);
            }
            else
            {

                return ToProblem(result.Errors);
            }
        }

        public static ActionResult ToActionResult(Result result){
            if (result.IsSuccess)
            {
                return new OkResult();
            }
            else
            {

                return ToProblem(result.Errors);
            }
        }
        protected static ObjectResult ToProblem(IReadOnlyList<Error> errors)
        {
            var firstError = errors.First();
            var statusCode = firstError.ErrorType switch
            {
                ErrorType.Failure => StatusCodes.Status500InternalServerError,
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.InvalidCredentials => StatusCodes.Status401Unauthorized,
                _ => StatusCodes.Status500InternalServerError
            };

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = firstError.Code,
                Detail = firstError.Description,
                Extensions = { ["errors"] = errors.Select(e => new { e.Code, e.Description }) }
            };
            return new ObjectResult(problemDetails)
            {
                StatusCode = statusCode
            };
            
        }
       
       protected string GetEmailFromToken()
        {
            var emailClaim = User.Claims.FirstOrDefault(c => c.Type == "email")?.Value;
            if (emailClaim == null)
            {
                throw new UnauthorizedAccessException("Email claim not found in the token.");
            }
            return emailClaim;
        }
    }
}