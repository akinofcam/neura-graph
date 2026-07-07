using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command18 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler18 : IRequestHandler<Command18, string>
    {
        public async Task<string> Handle(Command18 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
