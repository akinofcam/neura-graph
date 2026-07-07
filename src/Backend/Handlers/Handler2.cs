using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command2 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler2 : IRequestHandler<Command2, string>
    {
        public async Task<string> Handle(Command2 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
