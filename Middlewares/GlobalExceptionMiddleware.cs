namespace WebApp.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleException(ex,httpContext);
            }
        }


        private async Task HandleException(Exception ex, HttpContext httpContext)
        {
            httpContext.Response.ContentType = "application/json";

            httpContext.Response.StatusCode = 500;

            await httpContext.Response.WriteAsJsonAsync(new { Error = ex.Message });
        }

    }
}
