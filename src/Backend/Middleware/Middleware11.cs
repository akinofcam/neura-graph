using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware11
    {
        private readonly RequestDelegate _next;

        public Middleware11(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 11 logic
            await _next(context);
        }
    }
}
