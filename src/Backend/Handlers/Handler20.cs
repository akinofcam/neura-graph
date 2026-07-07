using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command20 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler20 : IRequestHandler<Command20, string>
    {
        public async Task<string> Handle(Command20 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
