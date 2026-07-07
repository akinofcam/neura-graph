using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command5 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler5 : IRequestHandler<Command5, string>
    {
        public async Task<string> Handle(Command5 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
