using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware18
    {
        private readonly RequestDelegate _next;

        public Middleware18(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 18 logic
            await _next(context);
        }
    }
}
