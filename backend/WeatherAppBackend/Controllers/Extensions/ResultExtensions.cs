using Microsoft.AspNetCore.Mvc;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Controllers.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToHttpResponse<T>(this Result<T> result) =>
        result switch
        {
            Success<T> success => new OkObjectResult(success.Data),
            NotFound<T> notFound => new NotFoundObjectResult(new { message = notFound.Message }),
            BadRequest<T> badRequest => new BadRequestObjectResult(new { message = badRequest.Message }),
            ExternalServiceError<T> externalError => new ObjectResult(new { message = externalError.Message })
            {
                StatusCode = StatusCodes.Status502BadGateway
            },
            InternalError<T> internalError => new ObjectResult(new { message = internalError.Message })
            {
                StatusCode = StatusCodes.Status500InternalServerError
            },
            _ => new ObjectResult(new { message = "Unknown error occurred" })
            {
                StatusCode = StatusCodes.Status500InternalServerError
            }
        };
}