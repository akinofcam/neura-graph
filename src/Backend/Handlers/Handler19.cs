using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command19 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler19 : IRequestHandler<Command19, string>
    {
        public async Task<string> Handle(Command19 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
