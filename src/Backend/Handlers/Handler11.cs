using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command11 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler11 : IRequestHandler<Command11, string>
    {
        public async Task<string> Handle(Command11 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
