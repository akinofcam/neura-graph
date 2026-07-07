using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command9 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler9 : IRequestHandler<Command9, string>
    {
        public async Task<string> Handle(Command9 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
