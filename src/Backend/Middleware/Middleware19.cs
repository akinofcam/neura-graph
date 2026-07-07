using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware19
    {
        private readonly RequestDelegate _next;

        public Middleware19(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 19 logic
            await _next(context);
        }
    }
}
