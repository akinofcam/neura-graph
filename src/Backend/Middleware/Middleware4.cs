using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware4
    {
        private readonly RequestDelegate _next;

        public Middleware4(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 4 logic
            await _next(context);
        }
    }
}
