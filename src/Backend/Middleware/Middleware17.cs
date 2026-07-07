using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware17
    {
        private readonly RequestDelegate _next;

        public Middleware17(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 17 logic
            await _next(context);
        }
    }
}
