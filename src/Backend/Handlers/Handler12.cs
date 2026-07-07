using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command12 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler12 : IRequestHandler<Command12, string>
    {
        public async Task<string> Handle(Command12 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
