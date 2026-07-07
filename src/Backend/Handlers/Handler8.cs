using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command8 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler8 : IRequestHandler<Command8, string>
    {
        public async Task<string> Handle(Command8 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
