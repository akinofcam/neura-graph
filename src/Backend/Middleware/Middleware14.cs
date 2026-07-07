using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware14
    {
        private readonly RequestDelegate _next;

        public Middleware14(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 14 logic
            await _next(context);
        }
    }
}
