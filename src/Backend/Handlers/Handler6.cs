using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command6 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler6 : IRequestHandler<Command6, string>
    {
        public async Task<string> Handle(Command6 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
