using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware6
    {
        private readonly RequestDelegate _next;

        public Middleware6(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 6 logic
            await _next(context);
        }
    }
}
