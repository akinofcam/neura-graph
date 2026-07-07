using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware3
    {
        private readonly RequestDelegate _next;

        public Middleware3(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 3 logic
            await _next(context);
        }
    }
}
