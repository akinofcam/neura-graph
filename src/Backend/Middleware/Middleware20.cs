using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware20
    {
        private readonly RequestDelegate _next;

        public Middleware20(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 20 logic
            await _next(context);
        }
    }
}
