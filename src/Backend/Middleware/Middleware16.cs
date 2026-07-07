using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware16
    {
        private readonly RequestDelegate _next;

        public Middleware16(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 16 logic
            await _next(context);
        }
    }
}
