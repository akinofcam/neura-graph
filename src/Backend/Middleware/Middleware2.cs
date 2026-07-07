using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware2
    {
        private readonly RequestDelegate _next;

        public Middleware2(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 2 logic
            await _next(context);
        }
    }
}
