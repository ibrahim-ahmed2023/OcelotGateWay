namespace Gateway.Middleware
{
    public class InterceptionMiddleware
    {
        private readonly RequestDelegate _next;
        public InterceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            context.Request.Headers["Referrer"] = "API-Gateway";
            await _next(context);
        }
    }
}
