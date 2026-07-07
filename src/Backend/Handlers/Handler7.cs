using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command7 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler7 : IRequestHandler<Command7, string>
    {
        public async Task<string> Handle(Command7 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
