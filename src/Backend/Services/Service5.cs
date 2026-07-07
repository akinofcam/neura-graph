using Microsoft.Extensions.Logging;

namespace NeuraGraph.Services
{
    public interface IService5
    {
        Task<string> ExecuteAsync(string input);
    }

    public class Service5 : IService5
    {
        private readonly ILogger<Service5> _logger;

        public Service5(ILogger<Service5> logger)
        {
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(string input)
        {
            _logger.LogInformation($"Executing Service5 with input: \{input}\");
            return $"Result from Service5\";
        }
    }
}
