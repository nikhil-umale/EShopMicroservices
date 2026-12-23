using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse> 
        (ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull, IRequest<TResponse>
        where TResponse : notnull
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            logger.LogInformation("[START] Handling request {RequestType} - Response {ResponseType} - Request Data: {RequestData}", 
                typeof(TRequest).Name, typeof(TResponse).Name, request);

            var timer = new Stopwatch();
            timer.Start();

            var response = await next();
            timer.Stop();

            var timeTaken = timer.Elapsed;

            if(timeTaken.Seconds > 5)
            {
                logger.LogWarning("[PERFORMANCE] Handling request {RequestType} - Response {ResponseType} - Request Data: {RequestData} - Time Taken: {TimeTaken}",
                    typeof(TRequest).Name, typeof(TResponse).Name, request, timeTaken.Seconds);
            }

            logger.LogInformation("[END] Handling request {RequestType} - Response {ResponseType} - Request Data: {RequestData}",
                typeof(TRequest).Name, typeof(TResponse).Name, request  );
            return response;
        }
    }
}
