using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command17 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler17 : IRequestHandler<Command17, string>
    {
        public async Task<string> Handle(Command17 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
