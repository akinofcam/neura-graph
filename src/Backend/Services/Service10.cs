using Microsoft.Extensions.Logging;

namespace NeuraGraph.Services
{
    public interface IService10
    {
        Task<string> ExecuteAsync(string input);
    }

    public class Service10 : IService10
    {
        private readonly ILogger<Service10> _logger;

        public Service10(ILogger<Service10> logger)
        {
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(string input)
        {
            _logger.LogInformation($"Executing Service10 with input: \{input}\");
            return $"Result from Service10\";
        }
    }
}
