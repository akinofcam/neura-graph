using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware12
    {
        private readonly RequestDelegate _next;

        public Middleware12(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 12 logic
            await _next(context);
        }
    }
}
