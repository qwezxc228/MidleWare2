public class FormMiddleware
{
    private readonly RequestDelegate _next;
    public FormMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext httpContext)
    {
        if(httpContext.Request.HasFormContentType==true)
        {
            await Console.Out.WriteLineAsync("to Form");
            httpContext.Request.Headers.Append("date", DateTime.Now.ToString());
        }
         await _next(httpContext);
        if(httpContext.Response.StatusCode == 200)
        {
           await Console.Out.WriteLineAsync("status 200");
        }
       
    }
}