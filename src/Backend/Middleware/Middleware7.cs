using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware7
    {
        private readonly RequestDelegate _next;

        public Middleware7(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 7 logic
            await _next(context);
        }
    }
}
