using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command13 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler13 : IRequestHandler<Command13, string>
    {
        public async Task<string> Handle(Command13 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
