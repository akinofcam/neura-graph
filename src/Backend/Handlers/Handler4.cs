using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command4 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler4 : IRequestHandler<Command4, string>
    {
        public async Task<string> Handle(Command4 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
