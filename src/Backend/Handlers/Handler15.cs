using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command15 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler15 : IRequestHandler<Command15, string>
    {
        public async Task<string> Handle(Command15 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
