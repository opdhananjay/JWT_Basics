
namespace WebApp.Middlewares
{
    public class RateLimitingMiddleware
    {
        // Stores the total number of requests received within the current time window.
        // This variable retains its value between requests because it is declared at class level.
        private int _requestCount = 0;

        // Represents the next middleware in the HTTP request pipeline.
        // Calling _next(httpContext) allows the request to continue to the next middleware/controller.
        private readonly RequestDelegate _next;

        // Maximum number of requests allowed within the configured time window.
        private readonly int _maxRequests = 5;

        // Stores the starting time of the current rate-limiting window.
        // It is initialized when the middleware instance is created.
        private DateTime _windowStart = DateTime.UtcNow;

        // Duration of the rate-limiting window in seconds.
        private readonly int _timeWindow = 60;

        // Constructor executes when ASP.NET Core creates the middleware instance.
        // The same middleware instance is normally reused for incoming requests.
        public RateLimitingMiddleware(RequestDelegate requestDelegate)
        {
            _next = requestDelegate;
        }

        // This method executes for every incoming HTTP request.
        public async Task InvokeAsync(HttpContext httpContext)
        {
            // STEP 1: Check whether the current time window has expired.
            // Subtract the window start time from the current UTC time
            // to calculate how many seconds have elapsed.
            if ((DateTime.UtcNow - _windowStart).TotalSeconds >= _timeWindow)
            {
                // STEP 2: If 60 seconds have passed, start a new time window.

                // Update the window start time to the current time.
                _windowStart = DateTime.UtcNow;

                // Reset the request counter because a new time window has started.
                _requestCount = 0;
            }

            // STEP 3: Increment the request counter for the incoming request.
            // Every incoming request increases the count by 1.
            _requestCount++;

            // STEP 4: Check whether the request count exceeds the maximum limit.
            // If 5 requests are already allowed, the 6th request will be blocked.
            if (_requestCount > _maxRequests)
            {
                // Set HTTP response status code to 429 (Too Many Requests).
                httpContext.Response.StatusCode = 429;

                // Return an error response to the client.
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    Message = "Rate limit exceeded. Try again later."
                });

                // Stop request execution here.
                // Do not allow the request to reach the next middleware or controller.
                return;
            }

            // STEP 5: If the request count is within the allowed limit,
            // allow the request to continue through the HTTP pipeline.
            await _next(httpContext);
        }
    }
}
