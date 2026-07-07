using Microsoft.Extensions.Logging;

namespace NeuraGraph.Services
{
    public interface IService9
    {
        Task<string> ExecuteAsync(string input);
    }

    public class Service9 : IService9
    {
        private readonly ILogger<Service9> _logger;

        public Service9(ILogger<Service9> logger)
        {
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(string input)
        {
            _logger.LogInformation($"Executing Service9 with input: \{input}\");
            return $"Result from Service9\";
        }
    }
}
