using System.Diagnostics;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // what is the correlation id? It is a unique identifier for each request, 
        //which can be used to trace and log requests across different services or components in a distributed system. 
        //In this case, it is generated as a new GUID and truncated to the first 8 characters for brevity.
        string correlationId = Guid.NewGuid().ToString("N")[..8];

        //what is the purpose of setting the correlation id in the response headers?
        //The purpose of setting the correlation id in the response headers is to allow clients and other services to track and correlate requests and responses. 
        // By including the correlation id in the response headers, it enables easier debugging and tracing of requests through logs and monitoring systems, 
        // especially in distributed architectures where multiple services may be involved in processing a single request.
        context.Response.Headers["X-Correlation-Id"] = correlationId;

        //what is the purpose of using a stopwatch in this middleware?
        //The purpose of using a stopwatch in this middleware is to measure the time taken to process the HTTP request.
        // By starting the stopwatch before invoking the next middleware and stopping it after the request has been processed,
        // it allows the middleware to log the elapsed time for the request.

        var stopwatch = Stopwatch.StartNew();
        //what is the purpose of stopwatch.StartNew() in this middleware?
        //The purpose of stopwatch.StartNew() in this middleware is to create a new instance of the Stopwatch class and start it immediately. 
        // This allows the middleware to measure the time taken to process the HTTP request from the moment 
        // it is invoked until the response is sent back to the client.
        _logger.LogInformation(
            "--> Starting request {CorrelationId}: {Method} {Path}", 
            correlationId, 
            context.Request.Method, 
            context.Request.Path);

        // what is the purpose of calling _next(context) in this middleware?
        // The purpose of calling _next(context) in this middleware is to pass control to the next middleware in the pipeline.
        await _next(context);

        //what is the purpose of logging the status code and elapsed time after the request has been processed?
        // The purpose of logging the status code and elapsed time after the request has been processed is to provide insights into the performance and outcome of the request.
        // By logging the status code, it allows developers and operators to monitor the success or failure of requests, 
        //while logging the elapsed time helps identify potential performance bottlenecks and optimize the application's response time.
        stopwatch.Stop();
        
        _logger.LogInformation(
            "<-- Finished request {CorrelationId}: {StatusCode} in {ElapsedMs}ms", 
            correlationId, 
            context.Response.StatusCode, 
            stopwatch.ElapsedMilliseconds);
    }
}