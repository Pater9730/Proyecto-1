
using P1.Models.Response;
using P1.Utilities.Exceptions;

namespace P1.Utilities.Middleware;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ProjectException exception)
        {
            logger.LogError(
                exception, "Exception Bussines occurred: {Message}", exception.Message);

            var problemDetails = new Error
            {
                Message = exception.Message
            };

            context.Response.StatusCode =
                StatusCodes.Status400BadRequest;

            await context.Response.WriteAsJsonAsync(problemDetails);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception, "Non expected exception occurred: {Message}", exception.Message);

            var problemDetails = new Error
            {
                Message = "Internal Server Error"
            };

            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(problemDetails);
        }
    }
}
