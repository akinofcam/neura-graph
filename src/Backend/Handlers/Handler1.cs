using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command1 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler1 : IRequestHandler<Command1, string>
    {
        public async Task<string> Handle(Command1 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
