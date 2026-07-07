using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware1
    {
        private readonly RequestDelegate _next;

        public Middleware1(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 1 logic
            await _next(context);
        }
    }
}
