using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware15
    {
        private readonly RequestDelegate _next;

        public Middleware15(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 15 logic
            await _next(context);
        }
    }
}
