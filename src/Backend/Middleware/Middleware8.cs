using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware8
    {
        private readonly RequestDelegate _next;

        public Middleware8(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 8 logic
            await _next(context);
        }
    }
}
