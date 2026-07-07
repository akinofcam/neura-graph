using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware10
    {
        private readonly RequestDelegate _next;

        public Middleware10(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 10 logic
            await _next(context);
        }
    }
}
