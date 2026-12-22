using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using FluentValidation;
using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;

namespace BuildingBlocks.Behaviors.Exceptions.Handler
{
    public class CustomExceptionHandler(ILogger<CustomExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError("Error message: {Exception}, Timestamp: {Timestamp}", exception.Message, DateTime.UtcNow);
            (string Detail,string Title, int statusCode) = exception switch
            {
                InternalServerException => (exception.Message, exception.GetType().Name, StatusCodes.Status500InternalServerError),
                ValidationException => (exception.Message, exception.GetType().Name, StatusCodes.Status400BadRequest),
                BadHttpRequestException => (exception.Message, exception.GetType().Name, StatusCodes.Status400BadRequest),
                NotFoundException => (exception.Message, exception.GetType().Name, StatusCodes.Status404NotFound),
                _ => (exception.Message, exception.GetType().Name, StatusCodes.Status500InternalServerError)
            };
            
            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = Title,
                Detail = Detail,
                Instance = httpContext.Request.Path
            };

            problemDetails.Extensions.Add("traceId", httpContext.TraceIdentifier);

            if(exception is ValidationException validationException)
            {
                problemDetails.Extensions.Add("ValidationErrors", validationException.Errors);
            }

            await httpContext.Response.WriteAsJsonAsync(problemDetails,cancellationToken);
            return true;
        }
    }
}
