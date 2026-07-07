using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware9
    {
        private readonly RequestDelegate _next;

        public Middleware9(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 9 logic
            await _next(context);
        }
    }
}
