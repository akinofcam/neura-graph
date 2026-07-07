using Microsoft.AspNetCore.Http;

namespace NeuraGraph.Middleware
{
    public class Middleware5
    {
        private readonly RequestDelegate _next;

        public Middleware5(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Middleware 5 logic
            await _next(context);
        }
    }
}
