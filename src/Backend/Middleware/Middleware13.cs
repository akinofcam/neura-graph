using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware13
    {
        private readonly RequestDelegate _next;

        public Middleware13(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 13 logic
            await _next(context);
        }
    }
}
