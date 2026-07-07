using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command16 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler16 : IRequestHandler<Command16, string>
    {
        public async Task<string> Handle(Command16 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
