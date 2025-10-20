

    public class TimeModdleware
    {
     
            private readonly RequestDelegate _next;
            public TimeModdleware(RequestDelegate next)
            {
                _next = next;
            }
            public async Task InvokeAsync(HttpContext httpContext)
            {
        try
        {
            await Console.Out.WriteLineAsync(httpContext.Request.Headers["date"]);
        }
        catch (Exception ex) { }
                await _next(httpContext);
               

            }
        }