using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command10 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler10 : IRequestHandler<Command10, string>
    {
        public async Task<string> Handle(Command10 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
