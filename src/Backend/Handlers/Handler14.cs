using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command14 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler14 : IRequestHandler<Command14, string>
    {
        public async Task<string> Handle(Command14 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
