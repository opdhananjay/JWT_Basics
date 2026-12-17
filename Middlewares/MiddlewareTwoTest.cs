namespace WebApp.Middlewares
{
    public class MiddlewareTwoTest
    {
        private readonly RequestDelegate _next;
        public MiddlewareTwoTest(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            Console.WriteLine("MiddlewareTwoTest: Before next middleware");
            await _next(httpContext);
        }



    }
}
