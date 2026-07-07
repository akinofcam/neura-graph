using MediatR;

namespace NeuraGraph.Handlers
{
    public class Command3 : IRequest<string>
    {
        public string Data { get; set; }
    }

    public class Handler3 : IRequestHandler<Command3, string>
    {
        public async Task<string> Handle(Command3 request, CancellationToken cancellationToken)
        {
            return $"Handled: \{request.Data}\";
        }
    }
}
