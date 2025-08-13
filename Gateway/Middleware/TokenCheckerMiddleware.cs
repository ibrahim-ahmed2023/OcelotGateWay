namespace Gateway.Middleware
{
    public class TokenCheckerMiddleware
    {
        private readonly RequestDelegate _next;
        public TokenCheckerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var requestPath = context.Request.Path.Value;
            if (requestPath!.Contains("account/login", StringComparison.InvariantCultureIgnoreCase) ||
                requestPath.Contains("account/register", StringComparison.InvariantCultureIgnoreCase) ||
                requestPath.Equals("/"))
            {
                await _next(context);
            }
            else
            {
                var authHeader = context.Request.Headers.Authorization;
                if (authHeader.FirstOrDefault() == null)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("sorry!, access denied");
                }
                else
                {
                    await _next(context);
                }
            }
        }
    }
}
