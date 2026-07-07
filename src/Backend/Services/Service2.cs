using Microsoft.Extensions.Logging;

namespace NeuraGraph.Services
{
    public interface IService2
    {
        Task<string> ExecuteAsync(string input);
    }

    public class Service2 : IService2
    {
        private readonly ILogger<Service2> _logger;

        public Service2(ILogger<Service2> logger)
        {
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(string input)
        {
            _logger.LogInformation($"Executing Service2 with input: \{input}\");
            return $"Result from Service2\";
        }
    }
}
